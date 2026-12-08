## Pattern

A grid simulation where every cell moves to its next state at the same moment.

## Key insight

Each next state depends only on the old states around it. So the update has to read old values everywhere before any cell is overwritten. A cell holds one bit of information, so it has spare room to carry its new state alongside its old one.

## Questions that lead there

1. If you update the top-left cell and then count its neighbours for the cell beside it, which value do you count?
2. How could you keep the old value for every cell until all counts are done?
3. A cell's value is 0 or 1. What is free in its number?
4. If the new state sits in a second bit, how do the counts still read only the old state?
5. What must happen after every cell is updated, before the board is returned?

## Traps

- **Counting a live cell with exactly three neighbours as a death.** Ask what the rule says for that case. Let them run `three-neighbours-trap`.
- **Letting a dead cell come alive with four or more neighbours.** Ask how many neighbours the rule asks for. Let them run `crowded-dead-trap`.

## Prerequisites

- Two-dimensional arrays and bounds checks at the edges.
- Bitwise operations, at least setting and shifting a bit.
