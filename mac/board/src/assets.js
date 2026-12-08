// Excalidraw loads its fonts from EXCALIDRAW_ASSET_PATH, and from a CDN when that is unset or a
// font isn't there. The app must work offline, so the fonts ship next to the page and the path
// points at the page's own folder. Imported first, before Excalidraw's modules run.
window.EXCALIDRAW_ASSET_PATH = new URL("./", document.baseURI).href;
