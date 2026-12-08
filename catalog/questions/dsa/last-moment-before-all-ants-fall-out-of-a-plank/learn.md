## Pattern

A collision puzzle where the collisions turn out not to matter, so each walker can be followed on its own.

## Key insight

Ants are identical, so turning around at a meeting is the same as passing through. Each ant then walks in a straight line, and the last fall is the largest single distance to the edge that ant faces.

## Questions that lead there

1. When two ants meet and turn, do the positions at each second change if you swap which ant is which?
2. If the ants pass through each other instead, where does each one end up?
3. For a walker going left, how far is it from the left end?
4. For a walker going right, how far is it from the right end?
5. Which of those distances decides the answer?

## Traps

- **Measuring from the nearer end.** Let them run `nearest-edge-trap`.
- **Measuring right walkers from the left.** Let them run `far-right-trap`.

## Prerequisites

- Reading a list once and tracking a maximum.
- The idea that identical objects can swap identities without anyone noticing.
