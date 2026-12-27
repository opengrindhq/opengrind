## Pattern

Many queries with a size limit, answered in an order we choose. Sort the queries so that rooms only ever get removed, and jump over the removed ones with union-find.

## Key insight

Answer the queries from the smallest minimum size up. A room too small for one query is too small for all the later ones, so it is removed once. Then only the nearest room left on each side of the preferred id can win.

## Questions that lead there

1. Show `question`. What makes a room a fair answer to a query, and what makes it the best one?
2. How would you answer the queries with no cleverness at all? Show `every-room`, then step through it.
3. How many looks is that for 100,000 rooms and 10,000 queries? Which looks are repeated?
4. Take one query, and leave out the rooms that are too small. How many of the others can win? Show `either-side`, one stage at a time.
5. You may answer the queries in any order. Which order means a room that is too small never has to come back?
6. What do you compare at each query, and who wins a tie? Show `rising-line`, then step through it.
7. The preferred id falls between two rooms, and both have been removed. How do you find the nearest ones left without walking past every removed room?
8. When a room goes, which two links have to change? Show `links`, and step to the first removal.
9. A walk followed two links to get to its end. How could the next walk from there be shorter? Step on through `links`.

## Traps

- **Looking only to the right.** Ask: "What if the nearest big room has a smaller id?" Let them run `left-side-trap`.
- **Giving a tie to the right side.** Ask: "Both are equally far. Which id is smaller?" Let them run `tie-lower-id`.
- **Answering the queries in the order given.** Ask: "The first query removed a room. Does the second one need it?" Let them run `example-2`.
- **Returning the answers in sorted order.** Ask: "Whose answer is the first one in your list?" Let them run `example-1`.
- **Removing a room of exactly the minimum size.** Ask: "Is a room of that size big enough?" Let them run `single-room`.
- **Reading a room past the end.** Ask: "What does a walk find when every room on that side is gone?" Let them run `nothing-big-enough`.

## Prerequisites

- Binary search for a place in a sorted list.
- Sorting a list of positions by a value they point to.
- Union-find, or following links until one points at itself.
