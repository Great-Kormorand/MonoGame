using System.Diagnostics;

namespace Microsoft.Xna.Framework.Graphics
{
    /// <summary>
    /// Contains the rendering state for drawing with an effect. <para/>
    /// An effect can contain one or more passes.
    /// </summary>
    public class EffectPass
    {
        private readonly Effect _effect;

        // The pass's shader for each stage, indexed by ShaderStage; null where the pass has none.
        private readonly Shader[] _shaders;

        private readonly BlendState _blendState;
        private readonly DepthStencilState _depthStencilState;
        private readonly RasterizerState _rasterizerState;

        /// <summary>
        /// Gets the name of this pass.
        /// </summary>
		public string Name { get; private set; }

        /// <summary>
        /// Gets the collection of <see cref="EffectAnnotation"/> objects for this <see cref="EffectPass"/>.
        /// </summary>
        public EffectAnnotationCollection Annotations { get; private set; }

        internal EffectPass(    Effect effect, 
                                string name,
                                Shader[] shaders,
                                BlendState blendState, 
                                DepthStencilState depthStencilState, 
                                RasterizerState rasterizerState,
                                EffectAnnotationCollection annotations )
        {
            Debug.Assert(effect != null, "Got a null effect!");
            Debug.Assert(annotations != null, "Got a null annotation collection!");
            Debug.Assert(shaders != null && shaders.Length == (int)ShaderStage.Count, "Expected one shader slot per stage!");

            _effect = effect;

            Name = name;

            _shaders = shaders;

            _blendState = blendState;
            _depthStencilState = depthStencilState;
            _rasterizerState = rasterizerState;

            Annotations = annotations;
        }
        
        internal EffectPass(Effect effect, EffectPass cloneSource)
        {
            Debug.Assert(effect != null, "Got a null effect!");
            Debug.Assert(cloneSource != null, "Got a null cloneSource!");

            _effect = effect;

            // Share all the immutable types.
            Name = cloneSource.Name;
            _blendState = cloneSource._blendState;
            _depthStencilState = cloneSource._depthStencilState;
            _rasterizerState = cloneSource._rasterizerState;
            Annotations = cloneSource.Annotations;
            _shaders = cloneSource._shaders;
        }

        /// <summary>
        /// Begins this pass.
        /// </summary>
        public void Apply()
        {
            // Set/get the correct shader handle/cleanups.

            var current = _effect.CurrentTechnique;
            _effect.OnApply();
            if (_effect.CurrentTechnique != current)
            {
                _effect.CurrentTechnique.Passes[0].Apply();
                return;
            }

            var device = _effect.GraphicsDevice;

            // Vertex first, then pixel, then any later stage. A stage the device
            // does not support throws before anything is set for it.
            for (var s = 0; s < _shaders.Length; s++)
            {
                var shader = _shaders[s];
                if (shader == null)
                    continue;

                var stage = (ShaderStage)s;
                device.SetShader(stage, shader);

                // Update the texture parameters.
                SetShaderSamplers(shader, device.GetTextures(stage), device.GetSamplerStates(stage));

                // Update the constant buffers.
                for (var c = 0; c < shader.CBuffers.Length; c++)
                {
                    var cb = _effect.ConstantBuffers[shader.CBuffers[c]];
                    cb.Update(_effect.Parameters);
                    device.SetConstantBuffer(stage, c, cb);
                }
            }

            // Set the render states if we have some.
            if (_rasterizerState != null)
                device.RasterizerState = _rasterizerState;
            if (_blendState != null)
                device.BlendState = _blendState;
            if (_depthStencilState != null)
                device.DepthStencilState = _depthStencilState;
        }

        private void SetShaderSamplers(Shader shader, TextureCollection textures, SamplerStateCollection samplerStates)
        {
            foreach (var sampler in shader.Samplers)
            {
                var param = _effect.Parameters[sampler.parameter];
                var texture = param.Data as Texture;

                textures[sampler.textureSlot] = texture;

                // If there is a sampler state set it.
                if (sampler.state != null)
                    samplerStates[sampler.samplerSlot] = sampler.state;
            }
        }
    }
}