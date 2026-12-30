# Ultra HD rendering setup (URP)
Recommended starting values (adjust for target hardware):
- URP Render Scale: 1.0 on mobile, 1.25-1.5 on capable PC
- HDR: On for PC; test carefully on mobile
- MSAA: 4x on supported devices
- Main light: Soft Shadows, Medium/High resolution
- Shadow distance: 35-60 m (mobile), 80-120 m (PC)
- Texture import: 2K for hero assets, 1K for common props; use 4K selectively on PC
- Use Linear color space and baked lighting for static scenery.
- Use LOD Groups, Occlusion Culling, GPU instancing, and compressed textures.
- Add a Volume with Tonemapping (ACES), Bloom (subtle), Color Adjustments, and Ambient Occlusion if supported.

"8K" is a texture/output resolution, not a universal quality switch. For Android, prioritize stable frame rate and memory use over extreme texture sizes.
