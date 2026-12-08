## Pattern

A shortest-path search where the state is more than the position. Here the extra part is the set of keys held, which changes which cells can be entered.

## Key insight

Standing on the same cell with different keys gives different options, so a cell can need a second visit. The keys form a small set (at most six here), so a state can be a cell plus that set, and a plain breadth-first search over those states finds the fewest steps.

## Questions that lead there

1. With no locks, how would you find the fewest steps to one key?
2. Once a lock can be opened partway along a route, what does a cell need to remember besides its position?
3. Can a cell you have already visited become useful again? When?
4. How many possible key sets are there for six keys?
5. If you search one step at a time, what does the first state that holds every key tell you?

## Traps

- **Visiting a cell once.** Ask: "Could you need to come back past the start after picking up a key?" Let them run `trap-revisit`.
- **Only counting the keys.** Ask: "Two routes reach a cell holding one key each. Are they in the same situation?" Let them run `trap-same-count`.
- **Always the nearest key.** Ask: "Does the closest key always lead to the shortest route through the rest?" Let them run `trap-nearest-key`.

## Prerequisites

- Breadth-first search on a grid.
- Bit sets: one bit for each item that can be held.
