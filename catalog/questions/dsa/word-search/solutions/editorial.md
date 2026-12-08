## List every path of the word's length, then compare

From each cell, build every path that never reuses a cell and is as long as the word. Compare each finished path with the word, letter by letter, and return true as soon as one matches.

This is correct, but it builds every path first. Each cell has up to three new choices per step, so a 15-letter word from one cell means about 3 to the power 14 paths, and a 6 by 6 board repeats that from 36 starts. Nothing stops a path early, even when its first letter is wrong. Time is roughly m·n·3^L, space O(L).

## Depth-first search with marks that are undone

Start a search from each cell that matches the first letter. At each step, mark the current cell as in use, then try the four neighbours for the next letter. If a neighbour's search succeeds, the answer is true. Otherwise, unmark the current cell before returning, so other paths can use it.

Walk through the word TOGA on this board:

| Step | Cell | Letter | Marked |
|---|---|---|---|
| start | row 1, column 1 | T | that cell |
| down or up | row 0, column 1 | O | both |
| left | row 0, column 0 | G | three cells |
| down | row 1, column 0 | A | last letter, match |

The word is found on the first try. A search for GOAT fails at the O, since no neighbour of that O holds an A, and every branch is undone along the way.

A mismatch ends a branch at once, so most paths are never built. The worst case is still exponential in the word length, about m·n·4^L, but the stack holds only L frames: space O(L).
