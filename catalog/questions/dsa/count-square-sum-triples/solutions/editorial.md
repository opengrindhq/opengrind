## Check every triple

A triple has three numbers to choose, and each can be anything from 1 to `n`. We don't know in advance which choices fit.

The simplest way is to try them all. Take every `a` with every `b`, and add their squares. Then try every `c`, and count each one whose square equals that total.

The picture below does this for `n = 5`. The grid holds the total for every pair: the row is `a`, the column is `b`. A total that matches some `c` turns green, and one that matches none turns grey.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But three loops of `n` make O(n³) time, with O(1) space. At the largest `n`, 250, that is 15,625,000 checks.

Most of them are wasted. A pair tries every `c`, but at most one can match. We need a way to go straight to it.

## Try each pair of legs

Once `a` and `b` are chosen, the total is fixed. Squares only grow, so at most one `c` can have that total as its square. That `c` is the total's square root.

So drop the loop over `c`. Take the square root, rounded down to a whole number, and check that one value. The picture below puts three totals next to the squares, with `n = 12`. Each one shows a different result.

<figure data-figure="one-c"></figure>

The pair counts only when both checks pass:

- **`c × c` equals the total.** Rounding down always gives a whole number, even when the total isn't a square. Multiplying back finds that out.
- **`c` is at most `n`.** The total can be a square whose root is past the limit.

Now run it on the same grid, with `n = 5`. The same cells turn green, but no `c` is crossed out on the way.

<figure data-figure="pairs-and-root"></figure>

The green cells mirror each other across the diagonal. Each triple appears once as `(a, b, c)` and once as `(b, a, c)`, which is what the question asks for. The loops try both orders, so nothing needs doubling.

### Why nothing is missed

Every pair from 1 to `n` is tried. For each pair, the only `c` that could match is checked. So each triple is counted, and counted once.

The limit has a trap: `c` may be equal to `n`. With `n = 13`, the triple 5, 12, 13 fits, in both orders. Writing `c < n` drops both and returns 4, but the answer is 6.

A square root in floating point can land just below a whole number, and then rounding down gives one too few. Python's `math.isqrt` works on whole numbers, so it is exact. The C++ and Java code nudges `c` up or down until it is right. For totals this small, at most 125,000, JavaScript's `Math.sqrt` gives a square's root exactly.

### Cost

There are `n × n` pairs, and each takes a fixed amount of work. That is O(n²) time: 62,500 pairs at `n = 250`, in place of 15,625,000 checks. Only a few numbers are stored, so it is O(1) space.
