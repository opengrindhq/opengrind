## Pattern

Explore a graph of states one step at a time, so the first time you reach the goal you know the fewest steps.

## Key insight

Each arrangement of the puzzle is a node, and each slide is an edge to a neighbouring node. The fewest slides is the shortest path from the start to the solved layout. A search that expands all nodes one step away before any two steps away finds that path first.

## Questions that lead there

1. How many different arrangements can six cells have? Could you visit them all?
2. From one arrangement, how many slides are possible, and which cells does the empty one move into?
3. If a search goes deep down one line of slides, can its first answer be the shortest one?
4. Why does the search need to remember the arrangements it has already seen?
5. What should the search return when it has visited every reachable arrangement without finding the goal?

## Traps

- **Depth-first search for the shortest path.** Ask: "If the first path you find goes deep, is it the shortest?" Let them run `trap-long-way`.
- **Treating every arrangement as solvable.** Ask whether a board with two tiles swapped can ever reach the solved layout. Let them run `unreachable-swap`.

## Prerequisites

- Graphs as nodes and edges, and the queue that drives a search.
- Recording visited states so each one is handled once.
- Mapping a two-row grid to a flat list of cells.
