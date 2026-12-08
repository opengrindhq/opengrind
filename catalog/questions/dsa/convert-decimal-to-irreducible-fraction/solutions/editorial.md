## Combine, then cancel

The decimal is exactly `integer_part * 100000000 + fractional_part`, all over `100000000`. That pair is a correct fraction, but not necessarily the simplest one. Any factor the top and bottom share can be cancelled from both without changing the ratio.

The best cancellation uses the largest number that divides both. The Euclidean method finds it quickly: keep replacing the pair `(a, b)` with `(b, a % b)` until `b` is zero. The last nonzero `a` is that largest shared factor. Divide both by it, and the pair is irreducible, because nothing is left to share.

Walkthrough on `integer_part = 2` and `fractional_part = 40000000`:

- Top: `2 * 100000000 + 40000000 = 240000000`. Bottom: `100000000`.
- Euclid: `(240000000, 100000000)` becomes `(100000000, 40000000)`, then `(40000000, 20000000)`, then `(20000000, 0)`. The largest shared factor is `20000000`.
- Divide: `240000000 / 20000000 = 12` and `100000000 / 20000000 = 5`.

The answer is `[12, 5]`, which is 2.4.

Complexity: the Euclidean loop takes O(log n) steps, where n is the top number, which is under 10^16, so only a few dozen steps. Space is O(1). Both numbers fit in 64-bit integers.

A tempting shortcut is to divide by 10 while both numbers end in zero. That misses a shared 5 or 2 that is not a full ten, so it fails on 0.5.
