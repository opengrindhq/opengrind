## Check every number in the range

Go through the numbers from `start` to `finish`. For each one, check that its text ends in `s` and that every digit is at most `limit`. Count the ones that pass. The check is correct, but the range can hold 10^15 numbers, so the time is O(finish − start). This only works for short ranges.

## Count the leading parts up to each bound

Every powerful number is a leading part followed by `s`. Write `L` for the number of digits in `s`. The number is `p × 10^L + s`, where `p`, the leading part, has every digit at most `limit`. So the question becomes: how many valid leading parts `p` give a number at most `n`?

Find the largest `p` with `p × 10^L + s ≤ n`, which is `(n − s) / 10^L` rounded down. Then count the leading parts from 0 up to that bound, with every digit at most `limit`. Do this for `finish`, and for `start − 1`, and subtract.

To count parts up to a bound, go digit by digit from the left, with `w = limit + 1` as the number of allowed digits. At each position with digit `d`, each allowed digit smaller than `d` starts a family of parts. The positions after it are free, so that family has `w` to the power of the positions left. There are `min(w, d)` such digits. If `d` is above `limit`, stop. If every digit was allowed, the bound itself counts, so add one.

Walkthrough on the first example, `start = 100`, `finish = 1400`, `limit = 5`, `s = "35"`. Here `w = 6` and `10^L = 100`.

| Count | Bound on the leading part | Digit steps | Count up to bound |
|---|---|---|---|
| Up to 1400 | (1400 − 35) / 100 = 13 | digit 1: 1 smaller allowed digit × 6 = 6. Digit 3: 3 smaller allowed digits × 1 = 3. Every digit allowed, add 1 | 10 |
| Up to 99 | (99 − 35) / 100 = 0 | digit 0: 0 smaller digits. Every digit allowed, add 1 | 1 |

The answer is 10 − 1 = 9. The one number counted below `start` is 35 itself.

The walk does a fixed amount of work for each digit of `finish`, so the time is O(log finish), and the space is O(1).
