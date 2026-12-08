## Pattern

Grow a covered stretch from one end, and at each step take the piece that reaches furthest from what is already covered.

## Key insight

Once a stretch is covered up to some point, the next tap only needs to start inside that stretch. Among those taps, the one reaching furthest is always a safe choice, because it leaves the most ground covered for the steps that follow.

## Questions that lead there

1. Which taps could water the very first point?
2. Once the watered part ends at some point, which taps can you add without leaving a gap?
3. Of those, which one would you pick, and why?
4. After you add it, what new taps become usable?
5. How could you find the best tap at each step without rechecking every tap?

## Traps

- **Taking the tap at the edge.** Ask: "Is the tap at the watered edge always the one that reaches furthest?" Let them run `edge-tap-trap`.
- **Taking the furthest reach anywhere.** Ask whether that tap connects to the watered part. Let them run `far-reach-trap`.

## Prerequisites

- Covering a line with intervals, and what a gap means.
- Greedy choices and why a best-now choice can be safe.
- A single pass over an array while keeping a running maximum.
