// MonoGame - Copyright (C) MonoGame Foundation, Inc
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System;
using System.IO;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Effect;
using NUnit.Framework;

namespace MonoGame.Tests.ContentPipeline
{
    /// <summary>
    /// Checks the MGFX files the compiler writes against the fork's format revision.
    /// A structural reader that walks every record lives in MGCompute's validation tools.
    /// </summary>
    [Category("Effects")]
    class MgfxFormatTests
    {
        private static int RuntimeVersion()
        {
            // Effect.MGFXHeader is private to the framework, which this assembly can't see.
            var header = typeof(Microsoft.Xna.Framework.Graphics.Effect)
                .GetNestedType("MGFXHeader", BindingFlags.NonPublic);
            Assert.That(header, Is.Not.Null, "Effect.MGFXHeader not found.");
            var field = header.GetField("MGFXVersion", BindingFlags.Public | BindingFlags.Static);
            Assert.That(field, Is.Not.Null, "Effect.MGFXHeader.MGFXVersion not found.");
            return (int)field.GetRawConstantValue();
        }

        [Test]
        public void CompilerWritesTheVersionTheRuntimeReads()
        {
            // The two constants live in different assemblies with nothing tying them together.
            Assert.That(EffectObject.Version, Is.EqualTo(RuntimeVersion()));
        }

        [Test]
        public void VersionIsAForkRevision()
        {
            // 12 to 99 belong to upstream: a fork file in that range would be misread
            // by an upstream runtime that later uses the same number.
            Assert.That(EffectObject.Version, Is.GreaterThanOrEqualTo(100));
            Assert.That(EffectObject.Version, Is.LessThanOrEqualTo(byte.MaxValue), "The header stores the version in one byte.");
        }

        [Test]
        [TestCase("Assets/Effects/Stock/BasicEffect.fx", TargetPlatform.DesktopGL)]
        [TestCase("Assets/Effects/Stock/BasicEffect.fx", TargetPlatform.DesktopVK)]
        [TestCase("Assets/Effects/Stock/BasicEffect.fx", TargetPlatform.WindowsDX12)]
        [TestCase("Assets/Effects/Stock/SpriteEffect.fx", TargetPlatform.WebGL2)]
        public void CompiledEffectHasForkHeader(string effectFile, TargetPlatform platform)
        {
            var code = BuildEffectCode(effectFile, platform);

            Assert.That(code.Length, Is.GreaterThan(14));
            Assert.That(System.Text.Encoding.ASCII.GetString(code, 0, 4), Is.EqualTo("MGFX"));
            Assert.That(code[4], Is.EqualTo(EffectObject.Version));

            // EffectProcessor hands over MemoryStream.GetBuffer(), so the code carries the
            // stream's unused capacity as trailing zeros after the MGFX tail.
            var end = code.Length;
            while (end > 0 && code[end - 1] == 0)
                end--;
            Assert.That(end, Is.GreaterThanOrEqualTo(14));
            Assert.That(System.Text.Encoding.ASCII.GetString(code, end - 4, 4), Is.EqualTo("MGFX"),
                "The effect must end with the MGFX tail (before any zero padding).");
        }

        private static byte[] BuildEffectCode(string effectFile, TargetPlatform platform)
        {
            var input = new EffectImporter().Import(effectFile, null);
            using var context = new TestProcessorContext(platform, Path.ChangeExtension(effectFile, ".xnb"));
            var output = new EffectProcessor().Process(input, context);
            return output.GetEffectCode();
        }
    }
}
