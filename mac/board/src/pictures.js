// Pictures: small hand-drawn things (a person, a phone, a video) from the picture library in
// board/pictures/pictures.json, bundled into board.js. The board engine inks a figure's pictures
// with them (engine/ink.js). Pure, so it can be tested in Node.

import library from "../pictures/pictures.json" with { type: "json" };

import { FONT_NUNITO, INK, base } from "./ink.js";

/** canonical name → the library's entry. */
export const PICTURES = new Map(library.pictures.map((p) => [p.name, p]));

/** The picture of a name, whose words may be joined by hyphens, as a sketch's shape line writes them. */
export function pictureNamed(name) {
  return PICTURES.get(name) ?? PICTURES.get(String(name).replace(/-/g, " ")) ?? null;
}

/** The interviewer's pen: hand-drawn, in the same ink as the typed drawings. */
const sketchy = () => ({ ...base, roughness: 1 });

/** Excalidraw's widths are 1, 2 and 4; a small drawing gets the next thinner, so an icon isn't all outline. */
function strokeWidthAt(width, scale) {
  const w = width ?? 2;
  if (scale >= 0.75) return w;
  return w >= 4 ? 2 : 1;
}

function pointsOf(points, scale) {
  return points.map(([x, y]) => [x * scale, y * scale]);
}

/** A line's box from its points, which Excalidraw doesn't work out for a line skeleton. */
export function pointsBox(points) {
  const xs = points.map((p) => p[0]);
  const ys = points.map((p) => p[1]);
  return { width: Math.max(...xs) - Math.min(...xs), height: Math.max(...ys) - Math.min(...ys) };
}

/**
 * Skeletons for one library picture at (x, y), scaled by `scale`. Every element carries
 * `customData.ident` (`<ident>:<n>`), so a redraw knows it again; the first shape that isn't text
 * is the drawing's anchor when `anchor` is set.
 *
 * @returns {object[]}
 */
export function pictureSkeletons(picture, { x, y, scale, part = "picture", anchor = false, ident }) {
  let anchored = !anchor;
  return picture.elements.map((e, n) => {
    const isText = e.type === "text";
    const thisPart = !anchored && !isText ? "anchor" : part;
    if (thisPart === "anchor") anchored = true;
    const customData = { part: thisPart, ident: `${ident}:${n}` };
    const at = { x: x + e.x * scale, y: y + e.y * scale };
    if (isText) {
      return {
        type: "text",
        ...at,
        text: e.text,
        fontSize: Math.max(8, Math.round(e.fontSize * scale)),
        fontFamily: FONT_NUNITO,
        strokeColor: INK.stroke,
        roughness: 0,
        ...(e.angle ? { angle: e.angle } : {}),
        customData,
      };
    }
    const look = {
      ...sketchy(),
      ...at,
      strokeWidth: strokeWidthAt(e.strokeWidth, scale),
      ...(e.strokeStyle ? { strokeStyle: e.strokeStyle } : {}),
      ...(e.angle ? { angle: e.angle } : {}),
      customData,
    };
    if (e.type === "rectangle" || e.type === "ellipse" || e.type === "diamond") {
      return {
        ...look,
        type: e.type,
        width: Math.max(1, e.width * scale),
        height: Math.max(1, e.height * scale),
        backgroundColor: e.fill ? INK.tint : "transparent",
        ...(e.round && e.type !== "ellipse" ? { roundness: { type: 3 } } : {}),
      };
    }
    // A freehand stroke goes in as a smooth line: Excalidraw builds a freedraw element only from
    // a pen, not from a skeleton.
    const points = pointsOf(e.points, scale);
    const closed = points.length > 2 && points[0][0] === points.at(-1)[0] && points[0][1] === points.at(-1)[1];
    return {
      ...look,
      type: e.type === "arrow" ? "arrow" : "line",
      points,
      ...pointsBox(points),
      ...(e.round || e.type === "freedraw" ? { roundness: { type: 2 } } : {}),
      ...(e.type === "arrow" ? { startArrowhead: null, endArrowhead: "arrow" } : {}),
      ...(e.fill && closed ? { backgroundColor: INK.tint } : {}),
    };
  });
}

/** How a picture is scaled to stand `height` high, no wider than `maxWidth`. */
export function pictureScale(picture, height, maxWidth = Infinity) {
  return Math.min(height / picture.height, maxWidth / picture.width);
}
