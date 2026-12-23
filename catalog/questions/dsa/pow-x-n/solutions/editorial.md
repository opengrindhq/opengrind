## Multiply x by itself n times

The definition is already an algorithm: `x` to the power `n` is `n` copies of `x` multiplied together. What makes the question hard is that `n` can be about two billion.

Start `result` at 1 and multiply by `x` once for each copy. The picture below does this for `x = 2` and `n = 9`.

<figure data-figure="one-at-a-time"></figure>

A negative `n` means one over the positive power. So first replace `x` with `1 / x` and flip the sign of `n`. After that, the loop is the same.

The answer is right, but there is one multiplication for each copy. That is O(|n|) time and O(1) space. The test `max-positive-exponent` asks for 2,147,483,647 of them, which is too slow.

## Square the base and halve the exponent

All the copies are equal, so every pair of them has the same product. Work out `x × x` once, and it stands for every pair. That one multiplication leaves half as many copies.

If the number of copies is odd, one copy has no partner. Multiply it into `result`, then pair up the rest.

The picture below runs this on the same nine copies of 2. Watch the bottom two rows: at every step, `result` times all the copies left is still 512.

<figure data-figure="pair-off"></figure>

Nine copies took four rounds, and a thousand copies would take ten. This is called fast exponentiation, or repeated squaring.

In the code, `exp` is the number of copies left and `x` is the value of each. Halving `exp` rounds down, which drops the copy that already went into `result`.

### A negative exponent

As before, take `1 / x` and flip the sign once, before the loop. The picture below does that for `x = -2` and `n = -3`. A negative `x` needs nothing special, since the multiplications work out the sign.

<figure data-figure="negative-power"></figure>

### Why it is right

A round replaces pairs with their squares, and may move one copy into `result`. Neither changes the full product. At the end no copies are left, so `result` holds the whole product.

When `n` is 0 there are no copies at all. The loop never runs, and `result` is 1, as it should be.

### The traps

The smallest 32-bit integer is -2,147,483,648, and the largest is 2,147,483,647. So flipping the sign of the smallest one doesn't fit in 32 bits. In Java it stays negative, and in C++ the result is undefined. If it stays negative, the loop never runs and the answer is 1. The test `min-exponent-tiny` catches this. The C++ and Java code copies `n` into a 64-bit `exp` first.

JavaScript has a trap of its own. Its `>>` and `&` work on 32-bit integers, so the code uses `% 2` and `Math.floor(exp / 2)`.

Dropping the sign without taking `1 / x` gives the positive power. On the test `negative-both`, that returns 4 and not 0.25.

### Cost

Each round halves the number of copies, so there are at most 32 rounds, with at most two multiplications in each. That is O(log |n|) time. Only `x`, `exp` and `result` are kept, so it is O(1) space.
