## Pattern

A shortest path where the allowed next step depends on how you got here, so the search tracks a node together with a small extra state.

## Key insight

Where a walk stands is not enough. Arriving at a node by red and arriving by blue give different options next. Keep a separate state for each arrival color, and the first time each state is reached gives its shortest walk.

## Questions that lead there

1. If the colors didn't matter, how would you find the fewest edges from node 0 to every node?
2. Does a valid walk have to switch color at every step? Can you find one that doesn't?
3. Can a node be reached by a red edge and also by a blue edge? Do those two arrivals give the same next moves?
4. How many separate states does each node need?
5. Why is the first time a state is reached also its shortest walk?
6. Once every state is settled, how do you get each node's answer?

## Traps

- **Ignoring the colors.** Ask: "Can your walk take two red edges in a row?" Let them run `red-chain-trap`.
- **Marking each node once.** Ask: "What color does the walk need next after its first visit?" Let them run `revisit-trap`.
- **Starting in one state only.** Ask what happens when the first edge from node 0 is blue. Let them run `blue-first`.
- **Printing 0 for a node that isn't reached.** Ask what the answer should be for a node no walk reaches. Let them run `disconnected`.

## Prerequisites

- Breadth-first search and its queue.
- Shortest paths in graphs where every edge counts the same.
