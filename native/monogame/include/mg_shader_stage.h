// MonoGame - Copyright (C) MonoGame Foundation, Inc
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

#pragma once

#include "api_enums.h"
#include "mg_common.h"

// MGShaderStage::Count counts every stage the enum declares, including Hull,
// Domain, Geometry and Compute, which no native backend binds yet. Per-stage
// graphics state (bound shaders, uniforms, textures, samplers) covers only the
// graphics stages, so size and loop over it with this instead of Count.
constexpr mgint MG_GRAPHICS_STAGE_COUNT = 2;

static_assert((mgint)MGShaderStage::Vertex == 0 && (mgint)MGShaderStage::Pixel == 1,
    "Graphics stage state is indexed by MGShaderStage; Vertex and Pixel must be 0 and 1.");

inline bool MG_IsGraphicsStage(MGShaderStage stage)
{
    return stage == MGShaderStage::Vertex || stage == MGShaderStage::Pixel;
}

// Stops the process, in every build, when a stage the graphics pipeline can't
// bind reaches an entry point that indexes per-stage state with it. The managed
// side throws before calling in with such a stage, so reaching this is a bug;
// an assert alone would compile out of release builds and leave an
// out-of-bounds write. On Windows the trap is __debugbreak, which a debugger
// can step past, so abort() makes sure execution never continues.
#define MG_REQUIRE_GRAPHICS_STAGE(stage) \
    do { \
        if (!MG_IsGraphicsStage(stage)) \
        { \
            MG_ERROR_PRINT("Unsupported shader stage for the graphics pipeline."); \
            MG_GENERATE_TRAP(); \
            abort(); \
        } \
    } while (0)
