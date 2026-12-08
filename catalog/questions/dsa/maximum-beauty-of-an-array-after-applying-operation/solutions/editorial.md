## Check each element as window start

Each element `x` can transform into any value in `[x - k, x + k]`. A set of elements can all take the same target value if and only if their intervals share a common intersection point. This holds precisely when the difference between the maximum and minimum elements in the set is at most `2 * k`.

Sorting `nums` groups close values together. Testing each element as the minimum and scanning forward to count all elements within distance `2 * k` correctly finds the maximum beauty: O(n²) time and O(1) space, but this quadratic approach times out when `n` reaches 100,000.

## Sort and sliding window

Because the problem asks for a subsequence, original relative order does not restrict which elements can be grouped. Sort `nums` in non-decreasing order.

Maintain a sliding window `[left, right]`. As the `right` pointer expands from 0 to `n - 1`:
- While `nums[right] - nums[left] > 2 * k`, increment `left` to shrink the window until the condition is restored.
- The window length `right - left + 1` is a valid group of elements that can all be made equal.
- Track the maximum window size seen.

Consider the first example, `nums = [5, 11, 2, 8]` with `k = 3` and `2 * k = 6`. Sorting gives `[2, 5, 8, 11]`:

| `right` | `nums[right]` | `left` | `nums[left]` | `nums[right] - nums[left]` | Action | Window size | Best |
|---|---|---|---|---|---|---|---|
| 0 | 2 | 0 | 2 | 2 - 2 = 0 <= 6 | Valid | 1 | 1 |
| 1 | 5 | 0 | 2 | 5 - 2 = 3 <= 6 | Valid | 2 | 2 |
| 2 | 8 | 0 | 2 | 8 - 2 = 6 <= 6 | Valid | 3 | 3 |
| 3 | 11 | 0 | 2 | 11 - 2 = 9 > 6 | Advance `left` to 1 | 3 - 1 + 1 = 3 | 3 |

The maximum beauty is 3.

Sorting takes O(n log n) time. The sliding window moves each pointer at most `n` times, taking O(n) time. Total time is O(n log n) and auxiliary space is O(1).
