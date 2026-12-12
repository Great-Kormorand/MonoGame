// MonoGame - Copyright (C) MonoGame Foundation, Inc
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System;
using Microsoft.Xna.Framework.Graphics;
using NUnit.Framework;

namespace MonoGame.Tests.Graphics
{
    // Stages the graphics pipeline can't bind yet. Every per-stage dispatch must
    // throw for these rather than fall through to the pixel stage.
    static class NonGraphicsStages
    {
        public static readonly ShaderStage[] All =
        {
            ShaderStage.Hull,
            ShaderStage.Domain,
            ShaderStage.Geometry,
            ShaderStage.Compute,
        };
    }

    [TestFixture]
    class ShaderStageTest
    {
        [Test]
        public void ValuesMatchMgfxStageIds()
        {
            // The MGFX stage byte stores these values, and the native MGShaderStage
            // enum is generated from this one, so they must never be renumbered.
            Assert.That((int)ShaderStage.Vertex, Is.EqualTo(0));
            Assert.That((int)ShaderStage.Pixel, Is.EqualTo(1));
            Assert.That((int)ShaderStage.Hull, Is.EqualTo(2));
            Assert.That((int)ShaderStage.Domain, Is.EqualTo(3));
            Assert.That((int)ShaderStage.Geometry, Is.EqualTo(4));
            Assert.That((int)ShaderStage.Compute, Is.EqualTo(5));
            Assert.That((int)ShaderStage.Count, Is.EqualTo(6));
            Assert.That(Enum.GetValues(typeof(ShaderStage)).Length, Is.EqualTo(7));
        }

        [TestCase(ShaderStage.Vertex, "vertex")]
        [TestCase(ShaderStage.Pixel, "pixel")]
        [TestCase(ShaderStage.Hull, "hull")]
        [TestCase(ShaderStage.Domain, "domain")]
        [TestCase(ShaderStage.Geometry, "geometry")]
        [TestCase(ShaderStage.Compute, "compute")]
        public void CompilerExceptionNamesTheStage(ShaderStage stage, string name)
        {
            var ex = new ShaderCompilerException("file.fx", "Main", stage, "errors", "source");
            Assert.That(ex.Message, Is.EqualTo($"Failed to compile {name} shader Main. See file.fx."));
        }

        [TestCaseSource(typeof(NonGraphicsStages), nameof(NonGraphicsStages.All))]
        public void ThrowIfNotGraphicsStageRejects(ShaderStage stage)
        {
            Assert.Throws<NotSupportedException>(() => ShaderStageSupport.ThrowIfNotGraphicsStage(stage));
        }

        [TestCase(ShaderStage.Vertex)]
        [TestCase(ShaderStage.Pixel)]
        public void ThrowIfNotGraphicsStageAccepts(ShaderStage stage)
        {
            Assert.DoesNotThrow(() => ShaderStageSupport.ThrowIfNotGraphicsStage(stage));
        }
    }

    [NonParallelizable]
    [RunOnUiTestFixture]
    class ShaderStageDeviceTest : GraphicsDeviceTestFixtureBase
    {
        [TestCaseSource(typeof(NonGraphicsStages), nameof(NonGraphicsStages.All))]
        public void SetConstantBufferThrows(ShaderStage stage)
        {
            Assert.Throws<NotSupportedException>(() => gd.SetConstantBuffer(stage, 0, null));
        }

        [TestCaseSource(typeof(NonGraphicsStages), nameof(NonGraphicsStages.All))]
        public void TextureCollectionThrows(ShaderStage stage)
        {
            Assert.Throws<NotSupportedException>(() => new TextureCollection(gd, 16, stage));
        }

        [TestCaseSource(typeof(NonGraphicsStages), nameof(NonGraphicsStages.All))]
        public void SamplerStateCollectionThrows(ShaderStage stage)
        {
            Assert.Throws<NotSupportedException>(() => new SamplerStateCollection(gd, 16, stage));
        }
    }
}
