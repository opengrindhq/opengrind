## Pattern

A shortest-path search over a line of spots, where the state is the spot plus one fact about the last move.

## Key insight

A backward jump can't follow another backward jump, so the spot alone doesn't say which jumps are allowed next. Adding one flag, whether the last jump went backward, gives each state a fixed set of moves. Then the first time the search reaches home is the fewest jumps.

## Questions that lead there

1. From spot 0, which spots can the bug reach in one jump? In two?
2. Does the next move depend only on the spot, or also on something about the last move?
3. What is the smallest set of facts that makes each move depend only on the current state?
4. If a state has been reached before, can reaching it again ever be cheaper?
5. How far up the line does the search need to go, given the input sizes?

## Traps

- **Two backward jumps in a row.** Ask: "After one backward jump, what is the bug allowed to do next?" Let them run `back-twice-trap`.
- **Forbidden spots on backward jumps.** Ask whether a backward landing on a forbidden spot is any different. Let them run `back-onto-forbidden-trap`.
- **Capping the search at home.** Ask whether the best route ever needs to pass above home. Let them run `overshoot-detour-trap`.
- **Assuming home is always reachable.** Ask what the two jump sizes say about which spots can ever be reached. Let them run `parity-wall`.

## Prerequisites

- Breadth-first search over a graph, with a queue and a visited set.
- Shortest paths in unweighted graphs, and why the first visit is the cheapest.
