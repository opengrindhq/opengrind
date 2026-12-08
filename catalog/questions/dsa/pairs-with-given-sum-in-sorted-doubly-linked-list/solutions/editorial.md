## Check every pair

Try every two values in the list and keep the pairs whose sum is `k`. Every pair of different nodes gets checked, so the answer is right. A list of 100,000 values has about 5 billion pairs, so this is too slow for the largest inputs. Time is `O(n^2)` and space is `O(1)` besides the output.

## Walk inward from both ends

The values are sorted, so the first value is the smallest and the last is the largest. Add those two and compare with `k`.

- If the total equals `k`, record the pair and move both markers inward. No other value can pair with either one.
- If the total is less than `k`, drop the first value. It can't reach `k` with anything still in play, because even the last value is too small for it.
- If the total is more than `k`, drop the last value. It can't reach `k` with anything still in play, because even the first value is too big for it.

Every step drops at least one value, so the walk finishes within `n` steps. Time is `O(n)` and space is `O(1)` besides the output.

Walkthrough of Example 1, with `values = [2, 3, 5, 6, 8, 11]` and `k = 11`:

| Left value | Right value | Total | Action |
|---|---|---|---|
| 2 | 11 | 13 | too big: drop 11 |
| 2 | 8 | 10 | too small: drop 2 |
| 3 | 8 | 11 | match: record [3, 8], move both |
| 5 | 6 | 11 | match: record [5, 6], move both |

The markers cross and the walk stops. The output is [[3, 8], [5, 6]].
