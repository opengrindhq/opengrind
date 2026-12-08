## Sort, then compare each step with the one before it

Sort the points by day. Each pair of neighbouring points makes one step. Two neighbouring steps can share a line only if they have the same steepness, that is, the same rise for the same run. Walk along the steps, compare each one with the step before it, and add a line whenever the steepness changes. A single point needs no line, so the answer for one point is 0; otherwise the count starts at 1.

To compare two steepnesses without dividing, cross-multiply. Steps with rise `r1` over run `d1` and rise `r2` over run `d2` match exactly when `r1 * d2 == r2 * d1`. Division would round, and two steepnesses that differ only in the last digits would look equal. The products can reach about 10^18, so use 64-bit integers.

On the third example, `[[2, 9], [4, 9], [6, 9], [9, 9], [12, 4]]`, the steps are: flat from day 2 to 9, then a drop from `(9, 9)` to `(12, 4)`. The first three steps are flat, so they match. The last step drops, so it needs a new line. The answer is 2.

Sorting costs O(n log n). The walk over the steps is O(n), and only a few variables are kept, so the space beyond the sort is O(1).
