## Try every score from the highest down

Take the distinct values from the largest down. For each score, keep only the cells at least that high, and search from the top-left corner for a way to the bottom-right corner. The first score that succeeds is the answer. A score works exactly when a route exists using only cells at least that high, so testing in order finds the best one.

There can be as many scores as there are distinct values, and each one costs a search over the grid. That gives O(V * m * n) time for V distinct values, with O(m * n) space. It is correct, but on a 100 by 100 grid of random values it does far more cell visits than the time limit allows.

## Binary search over the scores

If a route works for some score, it works for every lower score, because every cell that was at least the higher score is also at least the lower one. So the scores that work form a run that starts at the bottom of the sorted list. Sort the distinct values and binary search for the highest one that works. Each guess needs one search over the grid to check it.

The number of guesses is about the logarithm of the number of cells, and each guess costs O(m * n), so the total is O(m * n * log(m * n)) time and O(m * n) space.

## Walkthrough

Take the first example, `grid = [[5, 9, 1], [6, 8, 2], [7, 4, 9]]`. Its distinct values, sorted, are 1, 2, 4, 5, 6, 7, 8 and 9.

- The first guess is 6. The top-left cell is 5, so no route can score 6. The search moves the top end down.
- The next guess is 4. A route down the left side and across the bottom uses 5, 6, 7, 4 and 9, so 4 works. The bottom end moves up.
- The next guess is 5. The bottom-right corner is now cut off from the top-left cell by the 2 and the 4, so 5 does not work.

The last value that worked is 4, so the answer is 4.
