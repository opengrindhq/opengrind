## Multiply one term at a time

Each term comes from the one before it, so reaching term `n` is easy. The hard part is that `n` can be 100 million.

Start `value` at `a` and multiply by `r` until you reach term `n`. The picture below does this for `a = 3`, `r = 2` and `n = 4`.

<figure data-figure="one-copy-at-a-time"></figure>

Four terms have three arrows between them. So term `n` is `a` times `n - 1` copies of `r`, written `a × r^(n - 1)`.

It is tempting to multiply `n` copies. The picture below shows where that lands on the test `ten-steps-doubling`.

<figure data-figure="one-copy-too-many"></figure>

The values soon grow too large to store, so take the remainder by `10^9 + 7` after every multiplication. This is safe. The part you drop is a multiple of `10^9 + 7`, and it stays one however often you multiply it again.

There is one multiplication for each term after the first. That is O(n) time and O(1) space. The test `big-max-gp` needs 99,999,999 of them, which is too slow in Python. In C++, Java or JavaScript the loop can still finish in time, but the next idea needs only a few dozen.

## Pair up the copies

All the copies of `r` are equal, so every pair of them has the same product. Work out `r × r` once, and it stands for every pair. That one multiplication leaves about half as many copies.

If the number of copies is odd, one copy has no partner. Multiply it into `result`, then pair up the rest.

The picture below runs this on the nine copies of `ten-steps-doubling`. Watch the bottom two rows: `a` times `result` times all the copies left is always 512.

<figure data-figure="pair-off"></figure>

In the code, `exponent` is the number of copies left and `base` is the value of each. Halving `exponent` rounds down, which drops the copy that already went into `result`. The last round also squares `base` once more, but nothing uses that square.

This is called fast exponentiation, or repeated squaring. With a remainder after every multiplication, it is modular exponentiation.

### Why it is correct

A round replaces pairs with their squares, and may move one copy into `result`. Neither changes the full product. At the end no copies are left, so `a × result` is term `n`.

When `n` is 1 there are no copies at all. The loop never runs, `result` stays 1, and the answer is `a`.

### The traps

A zero ratio looks like a case to handle first: return 0 at once. The picture below shows why that fails on the test `single-term-zero-ratio`.

<figure data-figure="zero-ratio"></figure>

The loop needs no special case for it.

The other trap is the size of a product. Two remainders can multiply to about 10^18. That fits in 64 bits but not in 32, so the C++ and Java code uses 64-bit integers. An ordinary JavaScript number is exact only up to about 9 × 10^15, so that code uses `BigInt`.

### Cost

Each round leaves at most half the copies. So 99,999,999 copies take only 27 rounds, with at most two multiplications in each. That is O(log n) time. Only `result`, `base` and `exponent` are kept, so it is O(1) space.
