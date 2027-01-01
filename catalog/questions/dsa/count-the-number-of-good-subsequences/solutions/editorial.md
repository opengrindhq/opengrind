## Try every pick

A subsequence here is a set of positions, so call it a pick. Whether a pick is good depends on all its letters together. Add one more letter and a good pick can turn bad.

The simplest way is to try them all. Each position is taken or not, so the bits of a number from 1 to `2^n - 1` list every non-empty pick. For each one, count its letters and compare the largest count with the smallest. If they are equal, the pick is good.

The picture below does this for `aab`. Watch the counts beside the string.

<figure data-figure="every-pick"></figure>

Two of the good picks spell `a`, and two spell `ab`. They use different positions, so each one counts.

It is correct, because no pick is skipped. But there are `2^n` picks, and each takes up to `n` steps to check. That is O(n × 2^n) time and O(n) space. At 30 letters there are already a billion picks.

## Choose a count for every letter

Every good pick has one number behind it: how often each of its letters appears. Call it `f`. So count the picks for `f = 1`, then for `f = 2`, and so on, and add the results.

Why does fixing `f` help? Each letter now has a short list of choices: stay out, or keep exactly `f` of its copies. What one letter does never limits another. So we multiply the numbers of choices.

The picture below fixes `f = 2` for `aaabb`. Each row is a choice for `a`, and each column is a choice for `b`.

<figure data-figure="one-count"></figure>

A letter with `c` copies can keep `f` of them in "c choose f" ways, written C(c, f). Staying out is one more choice. So each letter multiplies the result by `1 + C(c, f)`.

One cell of every such grid leaves out all the letters. That is the empty pick, so each `f` loses 1.

The next picture is the real run, for every `f`. The code takes one letter at a time and multiplies its choices into each column.

<figure data-figure="all-counts"></figure>

The `f` goes up to the count of the most common letter. Stopping at the rarest letter loses picks: on `aab` it returns 5, but the answer is 6, because `aa` needs `f = 2`.

### Why nothing is missed or counted twice

A good pick has exactly one `f`, so it belongs to one column only. For that `f`, it fixes one choice for every letter, so it is one cell of that grid. And every cell except the empty one is a good pick.

### Working out C(c, f) quickly

C(c, f) is `c! / (f! × (c - f)!)`. Work out all factorials up to `n` once, each modulo `10^9 + 7`.

Division does not work directly on remainders. Instead, multiply by the modular inverse, the number that undoes a multiplication. Since `10^9 + 7` is prime, the inverse of `x` is `x^(10^9 + 5)`. We compute it once, for `n!`. Multiplying it by `n`, then `n - 1`, and so on gives the inverse of every smaller factorial.

### Cost

A letter with `c` copies needs `c` steps, one for each `f` it can reach. The copies of all letters add up to `n`, so this is O(n) time. The factorials and their inverses take O(n) space.
