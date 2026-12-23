## Try each root from 1 up

It is easy to check a root and hard to guess it. To check `x`, raise it to the power `n` and compare the result with `m`. But nothing in `n` and `m` says which `x` to check.

So try 1, then 2, then 3. If the power equals `m`, that guess is the root. If the power passes `m`, stop: every bigger guess gives even more.

The picture below looks for the square root of 15, the third example.

<figure data-figure="scan-each"></figure>

This is correct, because it skips no guess that could work. For `n` of 2 or more it is also quick: the square root of a billion is under 31,623. The trouble is `n` = 1. The root is then `m` itself, so the scan can try a billion guesses.

Each guess takes `n` multiplications, and there are about `m^(1/n)` guesses. That is O(n × m^(1/n)) time, which is O(m) when `n` is 1. Space is O(1).

## Binary search on the root

The scan learned one thing from a guess that was too big: every bigger guess is too big as well. The same holds the other way. If a guess is too small, every smaller guess is too small.

The picture below shows why, with the cubes of the first few guesses. Watch where the columns pass the target, 27.

<figure data-figure="one-split"></figure>

So we don't need to go in order. We can test a guess in the middle, and one test settles everything on one side of it.

Keep two guesses, `low` and `high`. If there is a root, it is always between them. Start `low` at 1 and `high` at `m`, since a root is never bigger than `m`. Then test the middle guess, `mid`.

- If its power equals `m`, return `mid`.
- If its power is below `m`, move `low` to `mid + 1`.
- If its power is past `m`, move `high` to `mid - 1`.

The picture below finds the cube root of 27. Each step crosses out `mid` and the side it settles.

<figure data-figure="halve-guesses"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Stop multiplying early

Guess 14 was thrown out after two multiplications, not three. Its product was already past 27, and multiplying by 14 again can't bring it back.

The picture below shows the multiplying inside each test.

<figure data-figure="stop-early"></figure>

This is not only about speed. A guess near 500 million, multiplied 30 times, is far too big for a 64-bit integer. With the early stop, the product before each multiplication is at most `m`. So it never grows past `m × m`, which fits.

### When there is no root

Sometimes no guess lands on `m`. The picture below looks for the square root of 15 again. This time a test also rules out the small side.

<figure data-figure="no-root"></figure>

When `low` passes `high`, every guess has been ruled out, so return -1.

### Why nothing is missed

A guess is crossed out only when its power is known to be below `m` or past `m`. The root's power is exactly `m`, so the root is never crossed out. Every test removes at least `mid`, so the search always ends.

### Two traps

Taking the root with decimals looks like a shortcut. In `cube-of-a-thousand`, 1000 to the power one third comes out just under 10. Cut to a whole number, that is 9, and the root 10 is missed.

Starting `high` at half of `m` looks safe, but it isn't when `n` is 1. In `first-power-of-three`, the root of 3 is 3 itself.

### Cost

Each test halves the range, so a billion guesses take at most 30 tests. Each test multiplies at most `n` times. That is O(n log m) time. Only a few numbers are kept, so space is O(1).
