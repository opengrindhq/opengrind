## Fewest coins, one total at a time

Every positive number that ends in `k` can be used as a coin. Then this is the fewest-coins problem: fill a table `fewest[t]` for each total `t` up to `num`, where `fewest[t]` is the least number of such numbers that add up to `t`. Each entry looks at every usable number once. Time O(num × coins), where there are about num / 10 usable numbers. Space O(num). At the limit of 3000, this is fast enough, but the table is wasteful: it answers for every total when only `num` matters.

## Try each count

Look only at the last digit first. If there are `c` numbers that each end in `k`, their sum ends in the same digit as `c × k`. That digit repeats every ten values of `c`, so counts above ten never add a new digit. For each count from 1 to 10, check two things:

1. The last digit of `c × k` matches the last digit of `num`.
2. The smallest possible sum, `c` times the smallest number ending in `k`, is at most `num`. For `k` equal to 0 that smallest number is 10.

Return the first count that passes both. If no count passes, return -1. A total of 0 needs no numbers, so return 0 first.

On the second example, `num = 30` and `k = 4`:

| Count | c × 4 | Last digit matches 0? | Smallest sum at most 30? |
|---|---|---|---|
| 1 | 4 | no | - |
| 2 | 8 | no | - |
| 3 | 12 | no | - |
| 4 | 16 | no | - |
| 5 | 20 | yes | 20 ≤ 30, yes |

The answer is 5, for example 4, 4, 4, 4 and 14. Time O(1), since there are at most ten counts. Space O(1).
