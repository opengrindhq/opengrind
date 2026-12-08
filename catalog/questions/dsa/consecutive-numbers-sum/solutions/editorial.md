## Try every starting number

Each way of writing `n` is a run with one first term. So for each first term `a` from 1 up to `n`, add `a`, `a + 1`, and so on, until the sum reaches `n`. Count the starts that land exactly on `n`.

This is correct, and for small `n` it is quick. But the starts run all the way to `n`, and for `n` near a billion that is far too many checks.

## Count the odd divisors of n

Take a run of `L` numbers starting at `a`. Its sum is `n = L·a + L(L−1)/2`. Multiply by two:

`2n = L × (2a + L − 1)`

The two factors differ by `2a − 1`, which is odd, so exactly one of them is even. The smaller factor is `L`, because the larger one is `2a + L − 1`, which is at least `L + 1`.

So every run is a way to split `2n` into two factors with one even and one odd. Going the other way, each odd divisor `d` of `n` gives one such split: the odd factor is `d`, and the even factor is `2n / d`. The smaller of the two is the length of the run. Each split gives exactly one run, so the answer is the number of odd divisors of `n`.

To count them, remove the factors of two, then count the divisors of what is left using trial division over odd numbers. That takes square-root time, and it needs no list of runs at all.

Walk through the third example, `n = 18`. Its odd divisors are 1, 3 and 9:

| Odd divisor | Even factor `2n / d` | Run length `L` | First term `a` | Run |
|---|---|---|---|---|
| 1 | 36 | 1 | 18 | 18 |
| 3 | 12 | 3 | 5 | 5 + 6 + 7 |
| 9 | 4 | 4 | 3 | 3 + 4 + 5 + 6 |

That gives 3 ways, matching the brute force.
