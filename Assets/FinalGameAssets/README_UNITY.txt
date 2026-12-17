ROYAL TRAINING GROUNDS: ORIGINAL-PIXEL EXTRACTED SPRITES

Source: a_highly_detailed_crisp_pixel_art_side_scroll_pla.png (2172 x 724).
All sprite RGB pixels are copied from source at a 1:1 pixel ratio; no resizing, AI redraw, or resampling.
Manual masks remove surrounding image pixels to give transparent backgrounds.
Some overlapping/occluded artwork is inseparable without manually repainting missing areas.
These are practical cutouts and may have minor silhouette/background artifacts at edges.

Unity: import PNGs into Assets. Set Texture Type to Sprite (2D and UI), Sprite Mode to Single for individual files, Filter Mode to Point (no filter), Compression to None, and a consistent Pixels Per Unit (e.g. 100).
The atlas is unscaled and transparent. For the atlas set Sprite Mode=Multiple then use Sprite Editor and Automatic slicing, or simply import the individual cutouts (recommended).
The atlas includes spacing; some cutouts have disconnected transparent geometry, so use the included individual PNGs for precise import.

Sprites include decor, training props, terrain, hazards, and moving platform.
The terrain crops are literal pixel crops from the scene and are best used as inspiration/texturing or unscaled pieces rather than promised seamless tiles.
For a fully working parallax scene, separate far/mid/near background layers are preferable to one precomposed background.
