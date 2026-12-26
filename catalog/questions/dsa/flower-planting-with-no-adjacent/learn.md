## Pattern

Greedy graph coloring: give each node, in a fixed order, the lowest label none of its labelled neighbours has.

## Key insight

A garden has at most three neighbours, so they block at most three types. One of the four types is always free, so planting in order never gets stuck.

## Questions that lead there

1. Show `question`. What makes a planting invalid?
2. How would you find a planting with no cleverness at all? How many plantings is that for 20 gardens?
3. Look at one garden only. How many types can its neighbours block, at most?
4. So how many of the four types are left for it, at least?
5. Does that depend on what the earlier gardens chose? What does it say about going back to change one?
6. Show `plant`, then step through it. Before each step, ask which types get crossed out.
7. At garden 2, two of its neighbours are still empty. Why can it ignore them?
8. Pick any path in the finished picture. Which of its two gardens made sure the types differ?
9. When you read the path `[1, 2]`, which gardens need to know about it? Show `one-end`, then step through it.

## Traps

- **Using only three types.** Ask: "Three neighbours have types 1, 2 and 3. What does this garden take?" Let them run `three-color-trap`.
- **Writing a path in one list only.** Ask whether garden 2 knows about garden 1 when its turn comes. Let them run `one-path-pair`.
- **Avoiding only the garden planted just before.** Every example passes this way. Ask which gardens garden 5 is joined to in a ring of five. Let them run `five-cycle`.

## Prerequisites

- Arrays, and a set or a few flags to mark which types are used.
- Lists of neighbours for an undirected graph.
