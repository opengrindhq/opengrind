// What the models' picture of the board looks like. Pure, so the sizes are unit-tested.

/** Mirrors `BoardSnapshot.maxLongEdge` in Swift: about 1,900 tokens at most for a square board. */
export const MAX_LONG_EDGE = 1200;

/**
 * Small drawings are rendered at up to twice their on-board size, like a Retina screenshot:
 * handwriting at 1× is a few pixels tall. Large ones are shrunk to fit `MAX_LONG_EDGE`.
 */
export const MAX_SCALE = 2;

/** Space around the drawing, in board pixels before scaling. */
export const PADDING = 24;

/**
 * The picture's colours, whatever the app's appearance: Excalidraw's own light rendering, dark
 * strokes on white. The models then see the same picture in either appearance, the one the picture
 * tests were run on (docs/mac/modules/board.md § The picture).
 */
export const PICTURE_BACKGROUND = "#ffffff";

/**
 * The size of the exported PNG for a drawing whose export canvas (bounds plus padding) is
 * `width` × `height` at scale 1. Excalidraw's `exportToBlob` calls this as `getDimensions`.
 *
 * @returns {{width: number, height: number, scale: number}}
 */
export function pictureDimensions(width, height, { maxLongEdge = MAX_LONG_EDGE, maxScale = MAX_SCALE } = {}) {
  const longEdge = Math.max(width, height, 1);
  const scale = Math.min(maxScale, maxLongEdge / longEdge);
  return {
    width: Math.max(1, Math.min(maxLongEdge, Math.floor(width * scale))),
    height: Math.max(1, Math.min(maxLongEdge, Math.floor(height * scale))),
    scale,
  };
}

/**
 * A number that changes whenever any element changes, deleted ones included (Excalidraw bumps an
 * element's `version` on every edit, and deleting is an edit). Excalidraw's own
 * `getSceneVersion` is the same sum; it is restated here so the reporter's tests need no DOM.
 */
export function sceneVersion(elements) {
  let sum = 0;
  for (const element of elements) sum += element.version;
  return sum;
}

/** Drawn things: elements not deleted. */
export function elementCount(elements) {
  let count = 0;
  for (const element of elements) if (!element.isDeleted) count++;
  return count;
}

/**
 * Drawn things that aren't the interviewer's: the candidate's own marks. The interviewer's carry
 * `customData.opengrind`, so this is a fact about the board, whoever's drawing it
 * is. The models are told it so that a drawing is never credited to someone who drew nothing.
 */
export function candidateElementCount(elements, interviewerMark) {
  let count = 0;
  for (const element of elements) if (!element.isDeleted && element.customData?.opengrind !== interviewerMark) count++;
  return count;
}
