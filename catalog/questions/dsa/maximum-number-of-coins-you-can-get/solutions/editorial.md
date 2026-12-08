## Repeatedly find max, second max, and min

In each round, the best greedy choice is to claim the second-largest available pile by pairing it with the largest available pile, while offloading the smallest available pile to the third participant. Searching for and removing these three elements from an array of size `m = 3 * n` takes `O(m)` per round across `n` rounds, leading to `O(m^2)` time.

## Sort and pick every second element from the top

Sorting all piles reveals the structure of the optimal choices in one pass.

Because we must play `n` rounds, the third participant will inevitably take `n` piles. To minimize the loss, we assign the `n` smallest piles in the entire array to the third participant. The remaining `2 * n` largest piles are then paired together: in each pair, the first participant takes the larger pile and you take the smaller pile.

After sorting `piles` in non-decreasing order:
- The third participant receives `piles[0]` through `piles[n - 1]`.
- The remaining piles from index `n` to `3 * n - 1` are split into pairs. You claim the piles at indices `n, n + 2, n + 4, ..., 3 * n - 2`.

Walk through the first example, where `piles = [3, 8, 5, 1, 10, 2]`:

1. Sort the piles: `[1, 2, 3, 5, 8, 10]`.
2. Here `m = 6`, so `n = 2` rounds are played.
3. The smallest `n = 2` piles are at indices 0 and 1 (values `1` and `2`).
4. The remaining piles from index 2 to 5 are paired: `(3, 5)` and `(8, 10)`.
5. You collect the second-largest of each pair: `piles[2] = 3` and `piles[4] = 8`.
6. Total coins collected: `3 + 8 = 11`.

### Complexity

- **Time Complexity:** Sorting `m` piles takes `O(m log m)`. Summing the `n` chosen piles takes `O(n)`. The total time is `O(m log m)` where `m` is the length of `piles`.
- **Space Complexity:** `O(1)` auxiliary space beyond what sorting requires in-place, or `O(m)` depending on the sorting implementation.
