## Pattern

Land appears one cell at a time. Update the count from what the new cell touches, instead of recounting.

## Key insight

A new land cell starts a new island, then joins each separate island it touches. Each join lowers the count by one. Two touching neighbours may already be in the same island, and then only one join happens.

## Questions that lead there

1. How many islands does one new cell make by itself?
2. Its neighbours are already land. How many islands can it join?
3. If two neighbours are already in one island, how many joins are real?
4. How would you tell, quickly, whether two land cells belong to the same island?
5. Once you can answer that, how do islands keep their identity as they grow?

## Traps

- **Counting a repeat as new land.** Ask what should happen when a cell is already land. Let them run `repeated-land`.
- **Subtracting for every neighbour.** Ask whether two neighbours can be on the same island. Let them run `ring-closes`.
- **Recounting the whole map.** Ask how long that takes for ten thousand operations on a million cells. Let them run `snake-path`.

## Prerequisites

- Grid neighbours, and bounds checks at the edges.
- Following parent links to a root.
