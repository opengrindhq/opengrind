## Try every split

Each position has three choices: left out, first side, or second side. The hard part is how fast those choices multiply.

The simplest way is to go through them all. For every split, work out the GCD of each side. Count the split if both sides have a number and the two GCDs are equal.

The picture below does this for two positions that both hold 3. Watch the first row: two empty sides look equal, but they don't count.

<figure data-figure="every-split"></figure>

Every allowed split comes up once, so the count is right. But `n` numbers have `3ⁿ` splits, each with up to `n` GCDs to work out. That is O(3ⁿ · n · log M) time, where `M` is the largest value, and O(n) space. Even 20 numbers make over 3 billion splits.

## Keep a count for each pair of GCDs

Most of that work is repeated. Look at splits 2, 4 and 5 in the picture above. Different positions are on the first side, but the two GCDs are the same: 3 and empty.

When a new number joins a side, the new GCD depends only on the old GCD and that number. **So later numbers can't tell apart two splits with the same pair of GCDs, and one count can stand for all of them.**

Keep a table with a row for each GCD of the first side and a column for each GCD of the second. Row or column 0 means that side is empty. This fits the arithmetic, because the GCD of 0 and `x` is `x`.

Take the numbers one at a time. Leaving `x` out keeps every count where it is, so the new table starts as a copy. Then each old count is added to two more cells: one for `x` on the first side, one for `x` on the second.

The picture below runs this on `[2, 2, 1]`. Watch how whole groups of splits move together.

<figure data-figure="gcd-table"></figure>

Each split sits in exactly one cell, so the cells where both GCDs are equal add up to the answer. Skip the cell for two empty sides.

Read from the old table and write to the new one. With a single table, the count that just put `x` on one side is read again, and `x` lands on both. On `[200]` that can give a count above 0, but one number can't fill two sides, so the answer is 0.

This is dynamic programming over pairs of GCD values. Each of the `n` numbers looks at up to `(M + 1)²` cells, so it takes O(n · M²) time. The table takes O(M²) space.

## Count by divisor pairs, then undo the overlap

The table asks for exact GCDs at every step. A looser question is much easier. How many splits use only multiples of `a` on the first side, and only multiples of `b` on the second?

Now the positions don't affect each other. A multiple of both has three choices. A multiple of just one has two. Any other position can only be left out. So multiply, then remove the splits with an empty side.

The picture below counts this for `a = 1` and `b = 2`.

<figure data-figure="choices"></figure>

A multiple of both `a` and `b` is a multiple of their least common multiple. So three counts of multiples and some powers of 2 and 3 are enough.

But those 7 splits aren't all GCD 1 against GCD 2. The first side may have GCD 2 as well. In the table, this count covers a block of cells: the rows that are multiples of `a`, in the columns that are multiples of `b`.

**Add and take away such blocks, and everything but the cell we want cancels.** The picture below does it for the same numbers. The cells with GCD 1 on both sides come first, then GCD 2.

<figure data-figure="blocks"></figure>

### Which blocks get which sign

To get GCD exactly `g`, use `a = g·k` and `b = g·l` for every `k` and `l` that fit. Each `k` has a sign:

- plus for 1,
- minus for a prime, such as 2, 3 or 5,
- plus for a product of two different primes, such as 6, and one more flip for each further prime,
- zero, so skipped, when a square such as 4 or 9 divides it.

The block's sign is the sign of `k` times the sign of `l`. Adding and removing overlapping groups like this is called inclusion-exclusion, and these signs are the Mobius values.

### Why everything else cancels

Take a side whose GCD is `6g`. It is in the blocks for `k` = 1, 2, 3 and 6, with signs plus, minus, minus, plus. They add up to 0. The same happens for every multiple of `g` above `g` itself: the signs of a number's divisors always add up to 0, except for the number 1. So only GCD `g` is left, on each side separately.

### Cost

For each `g` there are at most `(M / g)²` blocks. Over all `g` that is less than `2M²`, and each block needs one GCD. So it takes O(M² log M + n) time. The list's length hardly matters. The counts, powers and signs take O(M + n) space.
