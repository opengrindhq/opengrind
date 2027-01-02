## Clear column by column with exact integers

Some rows add nothing, because they can be built from the others. But the numbers rarely show which ones. In the fourth example, the last row is the first plus twice the third, and nothing about it looks special.

We could test every set of rows, but 500 rows have far too many sets. So we change the matrix until the answer is easy to see.

One move is safe: take a multiple of one row off another. We can always add it back, so the two rows can still build exactly the same rows as before. The rank doesn't change. Swapping two rows doesn't change it either.

Use that move to clear the matrix one column at a time. Find an unused row with a nonzero entry in the column. That entry is called a pivot. Take multiples of its row off the rows below, until the rest of the column is zero. Then that row is used, and we go to the next column.

The picture below runs this on the fourth example. Watch what happens to the last row, and to the column that has no pivot.

<figure data-figure="clear-columns"></figure>

### Why the pivots are the rank

Each pivot row has a nonzero entry where every row below it has zero. So no pivot row can be built from the ones below it, and all of them count. Every other row has become all zeros, so it adds nothing. The number of pivots is the rank.

Two columns need care. In column 1 the next unused row has a zero, but a lower row doesn't, so we swap. Code that skips the column instead returns 1 on `zero-pivot-trap`, and the answer is 2. In column 2 there is no pivot at all. The next column must then try the same row again, not the one after it.

### No decimals

Dividing with decimals is a trap. They round, so an entry that should be zero can come out tiny, and a row that adds nothing is counted. On the first example that can give 3, and the answer is 2.

Exact integers avoid it. Say the pivot is `head`, and the entry to clear is `lead`. Multiply the lower row by `head`, then take `lead` times the pivot row off it. Both products hold `head × lead` in this column, so the entry becomes exactly zero.

### Cost

The code multiplies numbers together for each pivot, so their length can double each time. After `r` pivots they can be `2^r` times as long as at the start. Multiplying two such numbers digit by digit takes about `4^r` steps, so the time is O(n m 4^r) and the space O(n m 2^r), where `r` is the rank. With 40 pivots it never finishes.

## Gaussian elimination on remainders

We never need the numbers themselves. We only ask whether an entry is zero. So keep each entry's remainder after dividing by a large prime `p`. It always stays below `p`, and an entry that is truly zero still has remainder zero.

Dividing works on remainders too. For every remainder except zero there is another one, its inverse, and the two multiply to 1. So instead of dividing by the pivot, multiply by its inverse: `pivot^(p - 2)`, worked out by repeated squaring.

The picture below runs the first example. An entry below zero turns into a large number, but the last row still becomes all zeros.

<figure data-figure="remainders"></figure>

Clearing columns to count pivots is called Gaussian elimination.

### Can a remainder mislead us?

Only in one direction. A nonzero entry that happens to be a multiple of `p` looks like zero, so a pivot can be missed. A pivot is never invented, so the count can be too low but never too high.

That is why we run it with two primes near a billion and keep the larger count. Both would have to miss at once. That is extremely unlikely, though it is not a proof.

### Cost

There are at most `min(n, m)` pivots. Each one updates up to `n` rows of `m` entries, and every entry is one short multiplication. So the time is O(n m min(n, m)). The copy of the matrix takes O(n m) space.
