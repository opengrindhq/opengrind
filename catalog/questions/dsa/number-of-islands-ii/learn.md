## Pattern

Union-find over cells that arrive one at a time. Update the count from what the new cell touches, instead of recounting.

## Key insight

A new land cell adds one island, then takes one away for every separate island it touches. Two neighbours that lead to the same root are in one island, so only one join happens.

## Questions that lead there

1. Show `question`. Why does the third operation lower the count, and why does the last one leave it alone?
2. With no cleverness, how would you count the islands after each operation? Show `recount`, then step through it.
3. How many cells does that read for ten thousand operations on a million cells? How many changed?
4. Which islands can one new land cell affect? Where would you look?
5. The new cell touches no land. What happens to the count? And if it touches one land cell?
6. It touches two land cells. Can you say what happens to the count without knowing more? Show `every-side`, then step through it.
7. So what must you be able to ask about two land cells? What could each cell store to answer it quickly?
8. If every island has one root, how do you join two islands in one write? Show `join`, then step through it.
9. In the last join on that picture, why is only one island taken away for two land neighbours?

## Traps

- **Taking one away for every land neighbour.** Ask whether two neighbours can be in the same island. Let them run `ring-closes`.
- **Counting a repeat as new land.** Ask what should happen when a cell is already land, and whether the list still gets a number. Let them run `repeated-land`.
- **Pointing the cell at the neighbour's root, but not joining the roots.** When the new cell links two islands, the first one's root must move too. The count goes wrong on a later operation. Let them run `example-2`.
- **Recounting the whole map.** Ask how long that takes on the largest map. Let them run `snake-path`.

## Prerequisites

- Grid neighbours, and bounds checks at the edges.
- Flooding one island from one cell.
- Following parent links to a root.
