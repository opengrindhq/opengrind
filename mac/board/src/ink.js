// The teacher's and the interviewer's ink: what every figure of theirs shares, whichever kind of round it is from.

/** The accent family: indigo, in every colour theme. Like the good and bad colours it is an identity, not the app's accent:
 *  in an interview the models are told the indigo drawings are the interviewer's; in a lesson indigo marks what the teacher
 *  points at or lights, and the learner's own drawings. In a theme's own accent it could pass for the candidate's black or
 *  the red that means wrong. In dark mode Excalidraw draws the canvas through an inverting filter, so it shows as a light
 *  indigo there. */
export const ACCENT = Object.freeze({
  stroke: "#5146f5",
  /** Indices, names and pointer labels: the accent, lighter. */
  muted: "#8a84f6",
  /** A highlighted cell, and a cache: the "fast" fill of the catalogue's figures. */
  tint: "#dedbfd",
  /** A store, a queue or a client: the catalogue's lighter fill for things that hold or send. */
  wash: "#efedfe",
});

/** The plain pen: the dark ink and grey the system look draws in (`pen` and `grey` in engine/ink.js TONES). Excalidraw's
 *  inverting filter turns it white on a dark board. */
export const PEN = Object.freeze({
  stroke: "#2c2a33",
  muted: "#86818f",
  /** A picture's fill. */
  tint: "#e7e6ec",
  /** A store, a queue or a client. */
  wash: "#f1f0f4",
});

/** Whether the teacher's line work and words are in the plain pen. Set once, when a room opens (`setPlainPen`). */
let plain = false;

/**
 * A lesson, debrief or help room draws the teacher's line work and words in the plain pen; an interview keeps the accent
 * family (formats/cues.json rights.rooms). The accent itself (ACCENT, the "accent" tone) is the same in every room.
 */
export function setPlainPen(on) {
  plain = on === true;
}

/** Whether the plain pen is on. */
export const plainPen = () => plain;

/** The room's own ink: the accent family in an interview, the plain pen in a lesson. Read when an element is made, never kept. */
export const INK = Object.freeze({
  get stroke() {
    return plain ? PEN.stroke : ACCENT.stroke;
  },
  get muted() {
    return plain ? PEN.muted : ACCENT.muted;
  },
  get tint() {
    return plain ? PEN.tint : ACCENT.tint;
  },
  get wash() {
    return plain ? PEN.wash : ACCENT.wash;
  },
});

/** Excalidraw's Nunito: a clean face, so the interviewer's drawing reads as typed, unlike handwriting. */
export const FONT_NUNITO = 6;

/** What every element of the engine starts from. */
export const base = Object.freeze({
  get strokeColor() {
    return INK.stroke;
  },
  backgroundColor: "transparent",
  fillStyle: "solid",
  strokeWidth: 1,
  roughness: 0,
  opacity: 100,
});
