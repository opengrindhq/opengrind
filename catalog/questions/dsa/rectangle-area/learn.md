## Pattern

Two shapes that may overlap. Measure each one, then correct for the part they both cover.

## Key insight

The shared part of two axis-aligned rectangles is itself a rectangle, with sides set by the tighter of the two edges on each side. When the rectangles do not meet, a side comes out negative. A negative side means no shared area, so it must be clipped to zero before multiplying.

## Questions that lead there

1. If the rectangles did not overlap, what would the answer be? What changes when they do?
2. Is the shared part a shape you already know how to measure?
3. For its left edge, which of the two left edges should you use? Why?
4. What does a negative width or height mean for a shared rectangle?
5. If the two rectangles are apart vertically, what is the shared width, and what is the shared height?
6. What if they are apart in both directions?

## Traps

- **Clipping only the width.** Ask what the shared height is when one rectangle sits above the other. Let them run `vertical-gap-trap`.
- **Not clipping at all.** Ask what two negative sides multiply to. Let them run `diagonal-gap-trap`.

## Prerequisites

- Area of a rectangle from its corners.
- The intersection of two intervals: the larger start, the smaller end.
- The inclusion and exclusion idea: add two sets, remove the part counted twice.
