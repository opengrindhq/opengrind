## Check every number up to the smaller one

A common factor divides both numbers, so it can't be bigger than the smaller of the two. That gives a fixed range to search: every whole number from 1 up to min(a, b).

For each candidate x, check both remainders. If a % x and b % x are both 0, x counts. Count those and return the total.

Take a = 45 and b = 30. The smaller number is 30, so the candidates are 1 to 30.

| x | 45 % x | 30 % x | Counts? |
|---|---|---|---|
| 1 | 0 | 0 | yes |
| 2 | 1 | 0 | no |
| 3 | 0 | 0 | yes |
| 5 | 0 | 0 | yes |
| 6 | 3 | 0 | no |
| 9 | 0 | 3 | no |
| 15 | 0 | 0 | yes |

Only 1, 3, 5 and 15 count, so the answer is 4. The other candidates that were skipped in the table all fail one of the two checks.

The loop runs at most 1000 times here, so this simple scan is fast enough at the limits. Faster methods exist, such as counting the factors of the greatest common divisor, but they are not needed for numbers this small.
