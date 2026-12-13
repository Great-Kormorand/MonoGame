// MonoGame - Copyright (C) MonoGame Foundation, Inc
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System;
using Microsoft.Xna.Framework.Graphics;
using NUnit.Framework;

namespace MonoGame.Tests.Graphics
{
    // The MGFX header's version byte decides which layout the reader expects.
    // Upstream owns 12 to 99; this fork's revisions start at 100.
    [NonParallelizable]
    [RunOnUiTestFixture]
    class MgfxVersionTest : GraphicsDeviceTestFixtureBase
    {
        private const int VersionOffset = 4; // after the "MGFX" signature

        private static byte[] StockEffectWithVersion(int version)
        {
            var code = (byte[])EffectResource.BasicEffect.Bytecode.Clone();
            code[VersionOffset] = (byte)version;
            return code;
        }

        [Test]
        public void StockEffectLoads()
        {
            // Until Phase 1 regenerates them, built-in effects are v10 where they're checked
            // in (DirectX 11, OpenGL), v11 in the GL4 build's generated headers, and v100
            // where the native build last compiled them (Vulkan, DirectX 12).
            var version = EffectResource.BasicEffect.Bytecode[VersionOffset];
            Assert.That(version, Is.EqualTo(10).Or.EqualTo(11).Or.EqualTo(100));
            Assert.DoesNotThrow(() => new Effect(gd, EffectResource.BasicEffect.Bytecode).Dispose());
        }

        [TestCase(12)]
        [TestCase(13)]
        [TestCase(50)]
        [TestCase(99)]
        [TestCase(101)]
        [TestCase(255)]
        public void RejectsVersionsItCannotParse(int version)
        {
            var ex = Assert.Throws<Exception>(() => new Effect(gd, StockEffectWithVersion(version)));
            Assert.That(ex.Message, Does.Contain("newer release"));
        }

        [TestCase(0)]
        [TestCase(9)]
        public void RejectsVersionsOlderThanTen(int version)
        {
            var ex = Assert.Throws<Exception>(() => new Effect(gd, StockEffectWithVersion(version)));
            Assert.That(ex.Message, Does.Contain("older release"));
        }
    }
}
