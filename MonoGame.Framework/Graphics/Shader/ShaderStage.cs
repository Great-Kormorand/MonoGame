// MonoGame - Copyright (C) MonoGame Foundation, Inc
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System;

namespace Microsoft.Xna.Framework.Graphics
{
    /// <summary>
    /// The shader stage to compile or set shader resources for.
    /// </summary>
    public enum ShaderStage
    {
        /// <summary>
        /// Vertex related shader resources, such as vertex shader and vertex buffers.
        /// </summary>
        Vertex = 0,
        /// <summary>
        /// Pixel related shader resources, such as pixel shader and pixel buffers.
        /// </summary>
        Pixel = 1,
        /// <summary>
        /// Hull shader (tessellation control) resources. Reserved: no backend supports this stage yet.
        /// </summary>
        Hull = 2,
        /// <summary>
        /// Domain shader (tessellation evaluation) resources. Reserved: no backend supports this stage yet.
        /// </summary>
        Domain = 3,
        /// <summary>
        /// Geometry shader resources. Reserved: no backend supports this stage yet.
        /// </summary>
        Geometry = 4,
        /// <summary>
        /// Compute shader resources.
        /// </summary>
        Compute = 5,
        /// <summary>
        /// The number of values in this enumeration, including stages the current
        /// graphics implementation does not support.
        /// </summary>
        Count = 6
    }

    internal static class ShaderStageSupport
    {
        /// <summary>
        /// The number of stages every backend supports: <see cref="ShaderStage.Vertex"/> and
        /// <see cref="ShaderStage.Pixel"/>, the first two values. Matches the native
        /// <c>MG_GRAPHICS_STAGE_COUNT</c>.
        /// </summary>
        internal const int GraphicsStageCount = 2;

        /// <summary>
        /// The exception for a stage that the code path it reached cannot handle.
        /// Every stage dispatch must route Vertex and Pixel explicitly and throw
        /// this for anything else, so a new stage can't fall through to Pixel.
        /// </summary>
        internal static NotSupportedException Unsupported(ShaderStage stage)
        {
            return new NotSupportedException($"Shader stage {stage} is not supported by this graphics backend.");
        }

        /// <summary>
        /// Throws unless <paramref name="stage"/> is Vertex or Pixel, the only stages the
        /// graphics pipeline binds today. Use it where a stage is passed on without a switch,
        /// such as into the native backends, whose per-stage arrays assume a graphics stage.
        /// </summary>
        internal static void ThrowIfNotGraphicsStage(ShaderStage stage)
        {
            if (stage != ShaderStage.Vertex && stage != ShaderStage.Pixel)
                throw Unsupported(stage);
        }
    }
}
