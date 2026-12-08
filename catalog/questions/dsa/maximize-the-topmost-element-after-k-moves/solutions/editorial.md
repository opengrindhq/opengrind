## Two ways to end on top

The top after the last move comes from one of two sources.

If you only take numbers off, then after `k` removals the top is `nums[k]`, which exists only when `k` is less than the length.

If you take off `k - 1` numbers and put one back on the last move, the top is any number from those first `k - 1`. The best of them is their largest.

Those are the two options. Zero moves leave the top as `nums[0]`. When there are more moves than numbers, you can take off every number and put back the largest as the last move. Spend any leftover moves putting numbers back and taking them off again; if the leftover count is odd, put back one other number first. A pile of one number is the exception: it alternates between empty and full, so an odd number of moves leaves it empty and the answer is `-1`.

Walk through `nums = [3, 1, 4, 1, 5]` with `k = 2`:

| Option | Moves | Top after |
|---|---|---|
| Take off 3, then take off 1 | 2 removals | `nums[2]` = 4 |
| Take off 3, then put 3 back | 1 removal, 1 restore | 3 |

The best is 4, so the answer is 4.

The method reads each number in the prefix at most once and does one lookup, so it takes O(n) time and O(1) extra space.
