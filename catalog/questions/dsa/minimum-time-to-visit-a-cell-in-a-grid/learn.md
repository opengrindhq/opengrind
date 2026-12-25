## Pattern

Dijkstra's shortest path on a grid, where the cost of a move depends on the second you make it.

## Key insight

You can wait only by stepping back and forth, two seconds at a time. So a cell can be stood on only at even seconds or only at odd ones. A closed neighbour is entered when it opens if the wait is even, and one second later if it is odd.

## Questions that lead there

1. Show `question`. Which cells can you be on at second 1? The corner opens at second 3. Can you be on it at second 3?
2. How would you find the answer if you just followed the clock? Show `sweep`, then step through it.
3. At second 1 both cells ahead are closed. What can you do, and what does it cost?
4. Look at the two tints. Is any cell ever both? Why not?
5. You are beside a closed cell. Which seconds can you step into it? Show `waiting`, then step through it.
6. So when do you enter a cell that opens at 4, and one that opens at 3?
7. Does it ever help to reach a cell later than you could? How many numbers do we need for each cell?
8. Of all the cells waiting, which one's second is safe to call final? Show `smallest-first`, then step through it.
9. Where can you not step back and forth? When is the answer -1?

## Traps

- **Ignoring even and odd.** Ask: "Can you be on the bottom-right cell at second 3 here?" Let them run `parity-trap`.
- **Always waiting one extra second.** Ask: "If the wait is even, when can you step in?" Let them run `wait-extra-trap`.
- **Missing the stuck start.** Ask: "What if both neighbours of the start are closed at second 1?" Let them run `stuck-at-start`.

## Prerequisites

- Walking a grid by its four neighbours, with bounds checks.
- Breadth-first search.
- A min-heap, and Dijkstra's shortest path.
