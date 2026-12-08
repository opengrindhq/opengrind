## Pattern

One pass with a running count that grows while a rule holds and resets when it breaks.

## Key insight

The best stretch ending at a number depends only on the stretch ending just before it. So one count, updated as you go, covers every stretch.

## Questions that lead there

1. Where can a stretch begin, and what does a stretch need at its first number?
2. What ends a stretch? List every way.
3. When a stretch ends, can a new one start right there?
4. Do you need to remember every stretch, or only the one that is still running?
5. How would you keep the best count you have seen so far?

## Traps

- **Checking the cap only at the start.** Ask: "What if a bigger number sits in the middle?" Let them run `over-cap-inside`.
- **Forgetting to start over at an even number.** Ask: "After 2 and 4, can a stretch begin at 4?" Let them run `even-restart`.
- **Ignoring the cap on an even start.** Ask: "What if an even number is over the cap? Can a stretch begin there?" Let them run `cap-at-start`.

## Prerequisites

- Walking an array with an index.
- Keeping a running count and a best-so-far value.
- Checking parity with the remainder after dividing by 2.
