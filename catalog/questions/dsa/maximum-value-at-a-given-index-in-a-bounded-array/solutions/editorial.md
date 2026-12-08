## Linear search on the peak value

To maximize `nums[index] = v`, we want the sum of the remaining array elements to be as small as possible. Since adjacent values can differ by at most 1 and each element must be at least 1, the optimal structure decreases by 1 in each step moving away from `index` until it hits 1, remaining 1 for any remaining cells.

For a chosen peak `v`, the left and right contributions can be computed directly in `O(1)` time using arithmetic progression sums. A linear search starts at `v = 1` and increments `v` until the minimum required sum exceeds `max_sum`.

While each check takes `O(1)` time, `v` can be as large as `max_sum` (up to `10^9`). Sequentially testing every value requires `O(max_sum)` time, which will time out. Space is `O(1)`.

## Binary search on the peak value

Because the minimum required sum strictly increases as the peak value `v` increases, the feasibility condition `min_sum(v) <= max_sum` is monotonic. This makes binary search ideal.

The search range is `[1, max_sum]`. For a candidate midpoint `v`:
1. At `index`, the element contributes `v`.
2. To the left (`L = index` elements):
   - If `v - 1 >= L`, the values form an arithmetic sequence from `v - 1` down to `v - L`.
   - If `v - 1 < L`, the values decrease from `v - 1` down to 1, and the remaining `L - (v - 1)` positions are all padded with 1.
3. Compute the right side (`R = n - 1 - index` elements) symmetrically.
4. If the total sum is at most `max_sum`, search higher (`lo = mid + 1`); otherwise, search lower (`hi = mid - 1`).

Walkthrough on `n = 3, index = 1, max_sum = 7`:
- For `v = 3`: left has 1 element of value 2, right has 1 element of value 2. Total sum is `3 + 2 + 2 = 7 <= 7`, so `v = 3` is feasible.
- For `v = 4`: left has 1 element of value 3, right has 1 element of value 3. Total sum is `4 + 3 + 3 = 10 > 7`, which is too large.
- The maximum valid peak is 3.

The binary search runs in `O(log(max_sum))` time and `O(1)` auxiliary space.
