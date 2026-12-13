// MonoGame - Copyright (C) MonoGame Foundation, Inc
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using MonoGame.Effect;
using MonoGame.Effect.TPGParser;
using NUnit.Framework;

namespace MonoGame.Tests.ContentPipeline
{
    /// <summary>
    /// The FX grammar's pass expressions for the hull, domain, geometry and compute stages.
    /// The parser accepts them; the compiler rejects them until it can build those stages.
    /// </summary>
    [Category("Effects")]
    class EffectGrammarTests
    {
        private static ShaderInfo Parse(string source)
        {
            var tree = new Parser(new Scanner()).Parse(source, "test.fx");
            Assert.That(tree.Errors.Select(e => e.Message), Is.Empty);
            return (ShaderInfo)tree.Eval();
        }

        private static (string model, string function) Stage(PassInfo pass, string keyword)
        {
            switch (keyword.ToLowerInvariant())
            {
                case "hullshader": return (pass.hsModel, pass.hsFunction);
                case "domainshader": return (pass.dsModel, pass.dsFunction);
                case "geometryshader": return (pass.gsModel, pass.gsFunction);
                case "computeshader": return (pass.csModel, pass.csFunction);
                default: throw new ArgumentException(keyword);
            }
        }

        [Test]
        [TestCase("HullShader", "hs_5_0")]
        [TestCase("DomainShader", "ds_5_0")]
        [TestCase("GeometryShader", "gs_5_0")]
        [TestCase("ComputeShader", "cs_5_0")]
        [TestCase("computeshader", "cs_5_0")]
        [TestCase("COMPUTESHADER", "cs_6_0")]
        public void ParsesExtraStagePassExpression(string keyword, string model)
        {
            var info = Parse(
                "technique T { pass P {\n" +
                "  VertexShader = compile vs_3_0 VS();\n" +
                $"  {keyword} = compile {model} Main();\n" +
                "  PixelShader = compile ps_3_0 PS();\n" +
                "} }\n");

            var pass = info.Techniques.Single().Passes.Single();
            Assert.That(Stage(pass, keyword), Is.EqualTo((model, "Main")));
            Assert.That(pass.vsFunction, Is.EqualTo("VS"));
            Assert.That(pass.psFunction, Is.EqualTo("PS"));
            Assert.That(pass.HasExtraStageShader, Is.True);
        }

        [Test]
        public void ParsesAllStagesInOnePass()
        {
            var info = Parse(
                "technique T { pass P {\n" +
                "  VertexShader = compile vs_5_0 VS();\n" +
                "  HullShader = compile hs_5_0 HS();\n" +
                "  DomainShader = compile ds_5_0 DS();\n" +
                "  GeometryShader = compile gs_5_0 GS();\n" +
                "  PixelShader = compile ps_5_0 PS();\n" +
                "  CullMode = None;\n" +
                "} }\n");

            var pass = info.Techniques.Single().Passes.Single();
            Assert.That(pass.hsFunction, Is.EqualTo("HS"));
            Assert.That(pass.dsFunction, Is.EqualTo("DS"));
            Assert.That(pass.gsFunction, Is.EqualTo("GS"));
            Assert.That(pass.csFunction, Is.Null);
            Assert.That(pass.rasterizerState, Is.Not.Null, "Render states still parse alongside the new stages.");
        }

        [Test]
        public void KeepsAPassWithOnlyAComputeShader()
        {
            // Before the new stages, a pass without a vertex or pixel shader was dropped.
            var info = Parse("technique T { pass P { ComputeShader = compile cs_5_0 CS(); } }\n");

            var pass = info.Techniques.Single().Passes.Single();
            Assert.That(pass.csFunction, Is.EqualTo("CS"));
            Assert.That(pass.HasAnyShader, Is.True);
        }

        [Test]
        public void StillDropsAPassWithNoShaders()
        {
            // The pass is dropped, and then the technique, which has no passes left.
            var info = Parse("technique T { pass P { CullMode = None; } }\n");
            Assert.That(info.Techniques, Is.Empty);
        }

        [Test]
        public void ExistingTokenValuesAreUnchanged()
        {
            // The new tokens were appended by hand so the generated enum keeps its numbering.
            Assert.That((int)TokenType.Pass_Declaration, Is.EqualTo(81));
            Assert.That((int)TokenType.PixelShader_Pass_Expression, Is.EqualTo(83));
            Assert.That((int)TokenType.VertexShader, Is.EqualTo(118));
            Assert.That((int)TokenType.PixelShader, Is.EqualTo(119));
            Assert.That((int)TokenType.InvBlendFactor, Is.EqualTo(225));
            Assert.That((int)TokenType.HullShader_Pass_Expression, Is.EqualTo(226));
            Assert.That((int)TokenType.ComputeShader, Is.EqualTo(233));
        }

        [Test]
        [TestCase("HullShader", "hs_5_0", "hull")]
        [TestCase("DomainShader", "ds_5_0", "domain")]
        [TestCase("GeometryShader", "gs_5_0", "geometry")]
        [TestCase("ComputeShader", "cs_5_0", "compute")]
        public void ProcessorRejectsExtraStages(string keyword, string model, string stage)
        {
            var dir = Path.Combine(Path.GetTempPath(), "mg-grammar-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                var file = Path.Combine(dir, "Extra.fx");
                File.WriteAllText(file,
                    "float4 VS(float4 p : POSITION) : POSITION { return p; }\n" +
                    "float4 PS() : COLOR { return 1; }\n" +
                    "void Main() { }\n" +
                    "technique T { pass P {\n" +
                    "  VertexShader = compile vs_3_0 VS();\n" +
                    $"  {keyword} = compile {model} Main();\n" +
                    "  PixelShader = compile ps_3_0 PS();\n" +
                    "} }\n");

                var input = new EffectImporter().Import(file, null);
                using var context = new TestProcessorContext(TargetPlatform.DesktopGL, Path.ChangeExtension(file, ".xnb"));
                var ex = Assert.Throws<InvalidContentException>(() => new EffectProcessor().Process(input, context));
                Assert.That(ex.Message, Does.Contain($"{stage} shader 'Main'"));
                Assert.That(ex.Message, Does.Contain($"does not support {stage} shaders yet"));
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }
    }
}
