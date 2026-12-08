## Sequential greedy group assignment

Sort the intervals by their start positions. For each interval, inspect all currently formed groups. If a group's latest interval ends strictly before the new interval begins, place the interval into that group. Otherwise, start a new group.

While correct, if `k` groups are formed, scanning every group takes O(n * k) time. In the worst case where all `100,000` intervals mutually overlap, this performs `100,000 * 100,001 / 2 ≈ 5 * 10^9` comparisons, timing out.

## Two pointers over sorted starts and ends

If `k` intervals overlap simultaneously at any point `x`, they pairwise intersect, so no two can share a group. Thus, at least `k` groups are mandatory. Conversely, we can always schedule intervals using exactly `max_overlap` groups (as in the classic Meeting Rooms problem). The problem is therefore equivalent to finding the maximum number of concurrent intervals.

Sort all start points and all end points independently into two arrays:
1. Maintain two pointers: `s` for `starts` and `e` for `ends`.
2. If `starts[s] <= ends[e]`, an interval has begun before an earlier one finished. Increment the active count `cur` and update `ans = max(ans, cur)`.
3. Otherwise, an interval has concluded. Decrement `cur` and advance `e`.

Consider `intervals = [[1, 4], [2, 6], [8, 9]]`:
- `starts = [1, 2, 8]`, `ends = [4, 6, 9]`.
- At start `1 <= 4`: active count becomes 1, maximum is 1.
- At start `2 <= 4`: active count becomes 2, maximum is 2.
- At start `8 > 4`: end `4` expires, active count drops to 1.
- At start `8 > 6`: end `6` expires, active count drops to 0.
- At start `8 <= 9`: active count becomes 1.

Sorting both lists dominates: O(n log n) time and O(n) space.
