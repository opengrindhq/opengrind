## Try every choice of k numbers

Every valid answer is a set of k positions. Try each set, add up the values, and keep the set with the largest total. This is correct, but the number of sets grows very fast. With 1000 numbers and k near 500 it is far too many to finish, so it is not practical. Its time is O(C(n, k) × k).

## Keep the k largest values, then restore their order

The total is largest when the chosen values are the k largest in the list. The order of the chosen values does not change their sum, so you can pick them first and worry about order afterwards.

1. Rank the positions by their values, largest first.
2. Keep the first k positions in that ranking.
3. Sort those k positions by index, so they are back in the order they appear in `nums`.
4. Read the values at those positions.

Walk through `[5, 1, 4, 2, 3]` with `k = 2`. Ranked by value, the positions are 0 (value 5), 2 (value 4), 4 (value 3), 3 (value 2), 1 (value 1). The first two are positions 0 and 2. Sorted by index they stay 0, 2, and the values are 5, 4.

Ranking takes O(n log n) time. The keep-and-restore step adds O(k log k) time, which is no more than that, and the lists take O(n) space.
