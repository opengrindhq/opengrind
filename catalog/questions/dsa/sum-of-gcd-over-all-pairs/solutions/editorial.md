## Add every pair

Checking every pair is correct. For each pair `i < j`, compute `gcd(i, j)` with Euclid's method and add it up. At `n = 5000` that is about 12.5 million pairs, each gcd taking O(log n) steps: O(n^2 log n) time and O(1) space. It is correct, but it does far more work than the method below.

## Count by the smaller piece

Let f(m) be the number of pairs `a < b <= m` that share no factor above 1. Each `b` from 2 onward has exactly `phi(b)` smaller partners that share no factor with it, where phi(b) counts those numbers. So f(m) is the sum of phi from 2 to m.

Now split all pairs by their gcd `d`. Divide both numbers of a pair with gcd `d` by `d`, and you get a pair up to `n // d` that shares no factor. So exactly f(n // d) pairs have gcd `d`, and together they add `d` times f(n // d). Add that over every `d` from 1 to `n`.

Phi for every number up to `n` comes from a sieve. Start each value at itself. For each prime `p`, scale every multiple of `p` by (1 - 1/p). That takes O(n log log n) time and O(n) space.

Walk through `n = 5`, the second example. Here phi(2), phi(3), phi(4), phi(5) are 1, 2, 2, 4.

| d | n // d | f(n // d) | d times f |
|---|---|---|---|
| 1 | 5 | 1 + 2 + 2 + 4 = 9 | 9 |
| 2 | 2 | 1 | 2 |
| 3 | 1 | 0 | 0 |
| 4 | 1 | 0 | 0 |
| 5 | 1 | 0 | 0 |

The total is 11, which matches the direct sum of the ten pairs.
