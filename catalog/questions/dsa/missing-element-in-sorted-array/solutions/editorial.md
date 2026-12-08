## Walk the gaps

Look at the gap between each pair of neighbours. Between `nums[i - 1]` and `nums[i]` there are `nums[i] - nums[i - 1] - 1` missing numbers. If `k` is no bigger than that gap, the answer sits inside it, just above `nums[i - 1]`. Otherwise, use up the whole gap, subtract it from `k`, and move on. If every gap is used up, the answer lies past the last value.

This is O(n) time and O(1) space. The list has at most 5 * 10^4 values, so a single pass is fast enough at these limits.

## Binary search on positions

The walk above can skip ahead. For each position `i`, count the missing numbers from `nums[0]` up to `nums[i]`: that is `nums[i] - nums[0] - i`. This count never goes down as `i` grows, so the first position where it reaches `k` can be found with binary search in O(log n) time, with O(1) space.

Once that position `lo` is known, the answer is `nums[0] + k + lo - 1`. The values before `lo` (other than `nums[0]`) each push the answer up by one.

Take example 1, `nums = [2, 3, 8, 15]` and `k = 4`. The counts at positions 0 to 3 are 0, 0, 4 and 10. The first count to reach 4 is at position 2, so `lo = 2`. The answer is `2 + 4 + 2 - 1 = 7`.

Walking the gaps gives the same result here: the gap between 3 and 8 holds 4 missing numbers, and the 4th of them is `3 + 4 = 7`.
