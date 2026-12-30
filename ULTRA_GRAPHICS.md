# URP Graphics Profile
For PC:
- Render Scale 1.25–1.5 (if GPU allows)
- HDR on, MSAA 4x, shadow distance 100m
- Main light soft shadows, high shadow resolution
- Add a Global Volume: ACES Tonemapping, Bloom (low), Color Adjustments, SSAO
- Use 2K/4K textures selectively; enable mipmaps and texture streaming.

For Android:
- Render Scale 0.8–1.0, MSAA 2x, shadow distance 25–40m
- Use ASTC texture compression where supported
- LOD Groups, occlusion culling, baked lighting, GPU instancing
- Limit particle count and realtime lights
- Profile on target phone; stable frame rate is more important than extreme resolution.

No script can turn primitive placeholder geometry into a finished 4K/8K art asset. Replace placeholders with original/licensed models, materials, animation clips and sound.
