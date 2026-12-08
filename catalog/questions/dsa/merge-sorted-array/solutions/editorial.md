## Copy in and sort

Copy the values of `nums2` into the free slots at the end of `nums1`, then sort all of `nums1`. The result is correct. It takes O((m + n) log(m + n)) time, and the sort needs some working space.

It works, but it throws away what we know: both halves are already sorted. A merge can use that.

## Fill from the back

The free slots sit at the end of `nums1`. They are the only slots you can write into without losing a value. So start from the back, with one index on the last real value of `nums1`, one on the last value of `nums2`, and one on the last slot.

Each step, compare the two values under the indices. Write the larger one into the last slot, and move that index and the slot index back by one. Stop when `nums2` is used up. Any values left in `nums1` are already in the right place.

Take `nums1 = [4, 6, 9, 0, 0]`, `m = 3`, `nums2 = [5, 7]`, `n = 2`:

| Compare | Write | nums1 after |
|---|---|---|
| 9 vs 7 | 9 into slot 4 | [4, 6, 9, 0, 9] |
| 6 vs 7 | 7 into slot 3 | [4, 6, 9, 7, 9] |
| 6 vs 5 | 6 into slot 2 | [4, 6, 6, 7, 9] |
| 4 vs 5 | 5 into slot 1 | [4, 5, 6, 7, 9] |

Each step fills one slot and reads at most two values, so the time is O(m + n) and the extra space is O(1). The writing slot always sits at or after the reading index in `nums1`, so no unread value is ever overwritten.
