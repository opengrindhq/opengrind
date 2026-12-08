## Pattern

A row of symbols where one kind of move changes two neighbours. Listing every move means checking each neighbouring pair.

## Key insight

Each move touches only two signs, so every new row is the old row with one small change.

## Questions that lead there

- Which two signs must sit side by side before a move can happen?
- Can one row offer more than one move?
- What does the row look like after one move?

## Traps

- `three-pluses` breaks a solution that stops at the first move it finds.
- `pair-at-end` breaks a loop that stops one step early.
- `two-minus` is a row with no moves. Its answer is empty.

## Prerequisites

- Reading a string by index.
- Building new strings from slices.
