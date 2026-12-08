## Check every position

For each position, add up the numbers before it and the numbers after it. Return the first position where the two totals match. Each check adds up to `n` numbers, and there are `n` positions, so this is O(n^2) time and O(1) extra space. It is correct and simple, but it adds the same numbers again and again.

## Keep a running left total

The right side never has to be added up. Find the total of the whole list once. Then walk left to right, keeping the total of the numbers already passed. At a position with left total `L` and number `x`, the right total is `total - L - x`. If the two match, return that position. Otherwise add `x` to `L` and move on.

Take `nums = [2, 3, -1, 8, 4]`. The whole total is 16.

| Position | Number | Left total | Right total (16 - left - number) | Match? |
|---|---|---|---|---|
| 0 | 2 | 0 | 14 | no |
| 1 | 3 | 2 | 11 | no |
| 2 | -1 | 5 | 12 | no |
| 3 | 8 | 4 | 4 | yes, return 3 |

The loop does one pass to find the total and one pass to check positions, so it is O(n) time. It keeps only a few numbers, so it is O(1) space.
