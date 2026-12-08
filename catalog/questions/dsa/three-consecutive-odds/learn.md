## Pattern

A single pass over a list, tracking a short-lived state that grows on one kind of item and resets on another.

## Key insight

Only the length of the current run of odd numbers matters. Even numbers end runs, and a run of three is the only thing worth reporting.

## Questions that lead there

- What makes a run of odd numbers break?
- Between two positions, what must you remember?
- Does the position of the odd numbers matter, or only how they sit together?

## Traps

- Counting every odd number in the array ignores adjacency. It fails on `split-odds`.
- Stepping through the array two places at a time skips runs that start at odd positions. It fails on `skips-by-two`.

## Prerequisites

- Parity, using the remainder after dividing by 2.
- Single-pass scanning with a counter.
