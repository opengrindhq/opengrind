## Sort by efficiency and re-sort candidate speeds

The team's performance is limited by whichever member has the lowest efficiency. If we decide that worker `i` has the lowest efficiency on the team, every other chosen teammate must have an efficiency at least as high as `efficiency[i]`. To maximize the performance, we should greedily pick the fastest `k - 1` other workers whose efficiencies are at least `efficiency[i]`.

Sorting workers by efficiency in descending order ensures that all workers seen before `i` meet this efficiency floor. However, re-sorting all candidate speeds at each step takes `O(i log i)` time, leading to `O(n^2 log n)` total time.

## Sort by efficiency and maintain a min-heap of speeds

Instead of re-sorting speeds at every step, we can maintain the top `k` speeds dynamically with a min-heap:

1. Pair each worker's efficiency and speed, and sort the pairs in descending order of efficiency.
2. Iterate through the sorted list. For each worker `(eff, spd)`:
   - Push `spd` into the min-heap and add `spd` to `speed_sum`.
   - If the heap size exceeds `k`, pop the smallest speed from the heap and subtract it from `speed_sum`.
   - Compute `performance = speed_sum * eff` and update the maximum performance seen.
3. Return the maximum performance modulo `10^9 + 7`.

Crucially, modulo arithmetic must only be applied at the very end when returning the result. Applying modulo during intermediate comparisons breaks the maximum search because smaller raw numbers can produce larger modular remainders.

Walk through the first example, where `n = 4, speed = [4, 7, 2, 8], efficiency = [8, 3, 10, 5], k = 2`:

1. Sorted pairs `(eff, spd)`: `(10, 2), (8, 4), (5, 8), (3, 7)`.
2. `eff = 10, spd = 2`: heap is `[2]`, `speed_sum = 2`. `perf = 2 * 10 = 20`.
3. `eff = 8, spd = 4`: heap is `[2, 4]`, `speed_sum = 6`. `perf = 6 * 8 = 48`.
4. `eff = 5, spd = 8`: push 8, heap exceeds size 2, pop 2. Heap is `[4, 8]`, `speed_sum = 12`. `perf = 12 * 5 = 60`.
5. `eff = 3, spd = 7`: push 7, heap exceeds size 2, pop 4. Heap is `[7, 8]`, `speed_sum = 15`. `perf = 15 * 3 = 45`.

The maximum performance is `60`.

### Complexity

- **Time Complexity:** Sorting workers takes `O(n log n)`. Each worker triggers one heap push and at most one heap pop in `O(log k)`. Total time is `O(n log n)`.
- **Space Complexity:** `O(n)` to store worker pairs and `O(k)` for the heap.
