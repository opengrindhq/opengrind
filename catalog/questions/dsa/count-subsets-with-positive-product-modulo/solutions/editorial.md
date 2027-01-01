## Try every selection

A selection's product can be enormous, and there can be a huge number of selections. Start with the second problem: how do we visit each one exactly once?

Pick from left to right. After picking a position, the next pick must come from further right. That way `-2, -4` is never counted again as `-4, -2`.

We don't need the product itself. A positive value keeps its sign, a negative value flips it, and a zero ends the branch. So each call carries only the sign, as 1 or -1.

The picture below runs this on the first example. Each line picks a value. When the last pick is made, a positive sign counts as one selection.

<figure data-figure="every-selection"></figure>

It is correct, because every selection has its own branch. But choosing `k` of `n` values can be done in C(n, k) ways, read "n choose k". Choosing 30 of 60 gives over 10^17 ways. The time is O(k · C(n, k)), and the calls in progress take O(k) space.

## Count by sign and sum over even negative picks

Look at what the first approach used: only signs. So 5 and 6 are interchangeable, and so are -1 and -7. Instead of trying values, count how many there are of each sign. Zeros belong to neither group, because one zero spoils any product.

<figure data-figure="signs"></figure>

Now build a selection from the two groups. Suppose we take two negatives and two positives. Two flips cancel, so the product is positive whichever ones we take. The picture below lists all of them for the fourth example.

<figure data-figure="pairs"></figure>

Every choice of negatives goes with every choice of positives, so the two counts multiply. With `j` negatives, the other `k - j` picks are positives. That makes C(neg, j) × C(pos, k - j) selections.

Flips cancel only in twos, so `j` must be even. Watch the crossed-out rows below: each holds an odd number of negatives, so all its products are negative.

<figure data-figure="splits"></figure>

### Choosing without listing

The number of ways to choose `b` of `a` items is a! / (b! × (a - b)!). Here a! multiplies every whole number from 1 to `a`, and is called a factorial. We build all of them once, dropping multiples of 1000000007 as we go.

But a remainder can't simply be divided. We need a number that undoes multiplying by b!, called its modular inverse. For a prime M, such as 1000000007, multiplying any `x` that is not a multiple of M by x^(M-2) leaves 1. That is Fermat's little theorem. So x^(M-2) undoes `x`.

Raising to a power takes about 30 rounds of squaring. We do that only for n!. The picture below fills in the rest, one multiplication each.

<figure data-figure="undo"></figure>

With both lists ready, each C(a, b) is two multiplications. When `b` is larger than `a`, there are 0 ways.

### Why nothing is missed

Every selection with a positive product has no zero and some even number of negatives. So it is counted in the row for that number, and in no other row.

Treating zeros as positives breaks this. On `nums = [0, 3]` with `k = 1`, that mistake returns 2, but the answer is 1.

### Cost

Counting signs, building the two lists and adding the rows each take one pass, so the time is O(n). The single power adds only about 30 rounds. The two lists take O(n) space.
