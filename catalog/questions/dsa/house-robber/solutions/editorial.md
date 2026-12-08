## Try every choice

At each shop, either rob it and move on two shops, or skip it and move on one. Take the better of the two branches. This is correct, but the same shops are visited again and again, and the number of branches grows roughly like 1.6 to the power n. At 100 shops it never finishes.

## Keep the best for each prefix

Let `best[k]` be the most coins available from the first `k` shops. The last shop is either skipped, which gives `best[k - 1]`, or robbed, which gives the total from the shops two places back plus its own coins. So `best[k] = max(best[k - 1], best[k - 2] + nums[k - 1])`. Filling the table takes O(n) time and O(n) space.

## Two running totals

Each step reads only the two entries before it, so the table can shrink to two variables. Keep the best total when the latest shop is taken and the best when it is skipped. Each new shop uses the skipped total plus its coins for the taken case, and the skipped case takes the larger of the old two. O(n) time, O(1) space.

Take `[4, 1, 1, 9, 2]`:

| Shop | Coins | Taken | Skipped |
|---|---|---|---|
| 1 | 4 | 4 | 0 |
| 2 | 1 | 1 | 4 |
| 3 | 1 | 5 | 4 |
| 4 | 9 | 13 | 5 |
| 5 | 2 | 7 | 13 |

The answer is the larger of the last two, 13.
