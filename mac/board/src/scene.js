// Checking what Swift hands to `load`. Pure, so it is unit-tested.

/**
 * The scene in `input`: `.excalidraw` JSON as a string (what Swift saves and loads), or the
 * parsed object. Only the shape is checked here; Excalidraw's `restore` repairs and upgrades the
 * elements themselves. Throws a TypeError for anything that isn't a scene.
 *
 * @returns {{elements: object[], files: object, appState: object}}
 */
export function parseScene(input) {
  let data = input;
  if (typeof input === "string") {
    try {
      data = JSON.parse(input);
    } catch (error) {
      throw new TypeError(`scene is not JSON: ${error.message}`);
    }
  }
  if (data === null || typeof data !== "object" || Array.isArray(data)) throw new TypeError("scene must be an object");
  if (data.type !== undefined && data.type !== "excalidraw") throw new TypeError(`scene type is "${data.type}", not "excalidraw"`);
  if (!Array.isArray(data.elements)) throw new TypeError("scene.elements must be an array");
  return {
    elements: data.elements,
    files: data.files && typeof data.files === "object" ? data.files : {},
    appState: data.appState && typeof data.appState === "object" ? data.appState : {},
  };
}
