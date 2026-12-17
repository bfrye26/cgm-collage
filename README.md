# CGM Collage

CGM Collage is a native Windows editor for building editorial headers, feature images, roundups, rankings, and social artwork from reusable multi-panel layouts.

![CGM Collage editor](reference-images/web-v1-ui.png)

## Highlights

- Native WPF desktop interface with a responsive SkiaSharp canvas
- 19 built-in editorial layouts plus eight flexible layouts
- Choose 1-64 image panels, add or delete panels, and import batches that grow the layout automatically
- Drag an image onto another panel to swap their images and edits; drag onto an empty panel to move it
- Drag the selected frame's sides or corners to resize it beyond the preset layouts
- Drag-and-drop image placement, panel selection, pan, zoom, rotate, flip, fill, and fit
- Brightness, contrast, saturation, opacity, borders, and shadows
- JPEG, PNG, and WebP export at common editorial and social sizes
- Undo/redo, autosave recovery, embedded images, and `.cgmcollage` project files
- Native, self-contained Windows installers for x64 and ARM64; no separate .NET or browser runtime required

## Magazine artwork

Choose **Magazine Frame 13:18** (2340 x 3240 px) for artwork inside page margins, or **Magazine Page 3:4** (2700 x 3600 px) for a whole page without bleed. These dimensions correspond to 7.8 x 10.8 inches and 9 x 12 inches respectively at 300 pixels per inch. Check the placed size and bleed requirements in your page layout software.

Select **Magazine Trio** for three stacked images with rising dividers and a larger middle panel. Drag either divider to adjust the split. Both sizes work with all layouts. The export includes only the collage, leaving margins, page numbers and other furniture to the page layout.

## Make a portrait collage

Choose **Output size** and select a portrait ratio (4:5, 3:4 or 2:3) or **Vertical 9:16** (up to 1080 x 1920). Choose **Auto Grid** to adapt the panel arrangement to the canvas, or **Rows** for a vertical stack. Fixed and custom layouts keep their relative panel positions. Changing size preserves image edits and supports undo.

Use **Vertical Grid** to fill columns from top to bottom, or **Columns** for tall strips. **Diagonal Up** and **Diagonal Down** stack photos with slanted edges. **Zigzag** alternates the slope and **Diagonal Grid** combines slanted rows with multiple panels. Flexible thumbnails follow your output proportions and panel count.

New imports respect camera orientation. To show a whole portrait photo in a rectangular panel, switch **Fill frame** to **Fit image** at 100% zoom. Previously saved images keep their existing rotation. Reimport a sideways photo to apply its camera orientation.

## Arrange a collage

Set **Collage images** to a number from 1 to 64 and click **Apply** (or press Enter). Auto Grid fills the canvas at every count, including uneven rows. Columns and Rows also adapt to the current count. The original editorial presets keep their designed panel counts.

Use **Add images.** to import several files at once. Existing images stay in place and extra files create more panels. Drop files onto a particular panel to replace its image, then fill empty panels and expand as needed. Imports that would exceed 64 panels are rejected without changing the collage. Reducing the count or applying a smaller preset asks before removing occupied panels.

Drag an image between panels to swap placement. Crop, zoom, rotation, flips, fit mode, opacity, and colour adjustments travel with the image; panel shape and borders stay in place. Hold **Shift** while starting a drag, or enable **Pan image**, to adjust the crop. Double-click a panel to choose an image. **+ Add panel**, **Duplicate panel**, and **Delete panel** provide quick layout changes. All these edits support undo and redo.

Select a frame, then drag an internal side or corner handle to move the shared divider. The panels on both sides resize together, keeping the grid filled without gaps or overlaps. Outer canvas edges stay fixed, and dividers stop before neighbouring panels collapse. This also works on empty panels and uneven grids. Angled dividers slide parallel to themselves, preserving their angle; their handles sit on the actual slanted edges. The layout becomes **Custom**; changing the image count or applying a layout arranges the panels again. Press **Escape** during a resize to restore every affected panel, or undo after releasing the mouse.

## Install the application

Download `CGM-Collage-Setup-x64.exe` for Intel/AMD computers or `CGM-Collage-Setup-arm64.exe` for ARM-based Windows computers from the latest GitHub release. Installation is per user and does not require administrator access.

## Build

Install the .NET 10 SDK and Inno Setup, then run:

```powershell
./build.ps1 -RuntimeIdentifier win-x64
./build.ps1 -RuntimeIdentifier win-arm64
```

The self-contained applications and architecture-specific installers are written to `artifacts/`.

## Keyboard and mouse

- Drop image files on the canvas to fill panels
- Drag an image between panels to swap placement
- Drag the selected frame's sides or corners to resize it; Escape cancels a resize
- Shift+drag, or enable Pan image, to reposition its crop
- Use the mouse wheel over the canvas to zoom the selected image
- `Delete` or `Backspace` clears the selected panel
- `Ctrl+S` saves the project
- `Ctrl+Z` / `Ctrl+Y` undo and redo

## Privacy

Images and project data remain on the computer. The application has no telemetry or cloud processing.

## License

MIT
