## Pattern

A walk on a graph where every edge must be used once. The trick is in what you record and in what order, not in the walk itself.

## Key insight

A walk that gets stuck can only be stuck at the trip's last stop. Every other airport that runs dry belongs to a loop that the walk entered earlier. Recording airports as they run dry, then reversing, puts each loop back in the right place.

## Questions that lead there

1. Take the smallest ticket from each airport on every step. Where does the walk stop, and what is left over?
2. If the walk stops early, can the unused tickets still be part of the trip?
3. Which airport is the only place the walk can finish?
4. When an airport runs dry, what do you know about the airports you came from?
5. In what order do airports run dry, and how do you turn that order into the trip?

## Traps

- **Stopping at the first dead end.** Ask: "What happens to the tickets you have not used?" Let them run `dead-end-trap`.
- **Taking the largest destination first.** Ask: "Does the problem want the first or the last alphabetical route?" Let them run `largest-first-trap`.
- **Taking the smallest onward ticket at an airport you will come back to.** Ask: "AAA has two onward tickets. Does the smaller one lead to a dead end?" Let them run `return-then-onward`.

## Prerequisites

- Graphs as lists of edges, and adjacency lists built from them.
- A stack, and the idea of a depth-first walk.
