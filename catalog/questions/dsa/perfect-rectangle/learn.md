## Pattern

Two conditions that must both hold: the total area matches the outer box, and the vertices pair up the way an exact fill forces them to.

## Key insight

If the pieces fill the box exactly, every point where edges meet is a vertex of an even number of pieces, except the four outer corners of the box, which belong to one piece each. Toggling every piece's vertices in a set leaves exactly those four points. The area check then rules out overlaps that would otherwise hide behind a matching vertex set.

## Questions that lead there

1. What two things must be true of an exact fill? Which one is easy to test?
2. Can the area check alone tell a fill from a pile of overlapping pieces? Build a small example that fools it.
3. Take a unit square drawn twice. What does toggling its vertices do?
4. At a point where two pieces meet along an edge, how many of them have that point as a vertex?
5. Which points should be left at the end? Why can't an interior point survive?

## Traps

- **Checking only the area.** Ask: "Can two pieces overlap and still add up to the box?" Let them run `overlap-equal-area`.
- **Checking only the vertices.** Ask what a piece added twice does to the total area. Let them run `duplicate-pieces-trap`.
- **Forgetting that pieces can touch.** Ask whether two pieces that share an edge overlap. Let them run `two-halves`.

## Prerequisites

- Axis-aligned rectangles and their area.
- Sets and toggling membership in a single pass.
- Finding a bounding box from many coordinates.
