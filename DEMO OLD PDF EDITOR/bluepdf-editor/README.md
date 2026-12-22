# BluePDF — PDF editor (HTML, CSS and JavaScript)

A browser-based PDF annotation editor with a white-and-blue interface. It uses PDF.js to display PDFs and pdf-lib to export annotations into a downloadable PDF.

## Run it

1. Extract the folder.
2. Open `index.html` in a modern browser. Internet access is required for the PDF.js and pdf-lib CDN scripts.
3. Choose a PDF and use the toolbar to annotate it.

If your browser blocks local PDF worker scripts, run a local static server from this folder, e.g. `python -m http.server 8000`, then open `http://localhost:8000`.

## Included

- PDF upload and page thumbnails
- Page navigation, zoom and fit-to-page
- Text annotations, freehand drawing, highlights, rectangles and image placement
- Undo, delete selected annotation, clear page annotations
- Export/download edited PDF
- Responsive white/blue UI

## Important limitations

This starter edits PDFs by adding annotations on top of pages; it does not directly rewrite or remove the original PDF text. Text placement is click-based; images are inserted at their natural aspect ratio with a default width. For production use, consider bundling dependencies locally, improving annotation selection/resizing, adding signature and shape controls, and testing a wider range of encrypted, scanned, and complex PDFs.
