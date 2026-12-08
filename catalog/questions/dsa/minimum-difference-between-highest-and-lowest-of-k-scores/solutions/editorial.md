## Sort and sliding window

To minimize the spread `max(S) - min(S)` among any chosen subset `S` of `k` scores, consider what happens when the array is sorted in ascending order. If we select `k` elements, the difference between the largest and smallest in that selection is minimized when those `k` elements are contiguous in the sorted array. Take any selection and look at its smallest element in the sorted array: the `k` neighbours starting there end no later than the selection's largest element, so that block is no wider.

Therefore, the problem reduces to:
1. Handle `k = 1`: any single element has spread `0`.
2. Sort `nums` in ascending order.
3. Slide a window of fixed length `k` across the sorted array. For each index `i` from `0` to `n - k`, the spread is `nums[i + k - 1] - nums[i]`.
4. The smallest spread across all windows is the answer.

On the first example, `nums = [8, 2, 14, 5]` and `k = 2`:

First sort `nums` to obtain `[2, 5, 8, 14]`. Then evaluate each window of length 2:

| Window index `i` | Subarray | Spread | Minimum so far |
|---|---|---|---|
| 0 | `[2, 5]` | `5 - 2 = 3` | 3 |
| 1 | `[5, 8]` | `8 - 5 = 3` | 3 |
| 2 | `[8, 14]` | `14 - 8 = 6` | 3 |

The minimum score difference is 3.

### Complexity

- **Time:** `O(n log n)`, where `n` is the length of `nums`. Sorting takes `O(n log n)` time, and the subsequent linear scan takes `O(n)` time.
- **Space:** `O(1)` auxiliary space if sorting in place (or `O(n)` depending on language sorting implementations).
