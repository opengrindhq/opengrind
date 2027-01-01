## Fill every shape

There can be `m^n` arrays, far too many to list. We need to count them without writing them out.

Look at the positions after the first. Each one either copies the value before it, which makes an equal pair, or changes it. Call the choice of which `k` positions copy a **shape**. Every array that counts has exactly one shape.

Once the shape is fixed, the count is a product. The first position can be any of `m` values. A copying position has 1 choice. A changing position has `m - 1`, because only the value before it is ruled out.

The picture tries every shape for the first example. Compare the products at the end of each row.

<figure data-figure="shapes"></figure>

This is correct, but the number of shapes explodes. An array of 41 values with 20 equal pairs already has about 138 billion of them. It takes O(n × C(n-1, k)) time, where C(n-1, k) is the number of shapes, and O(n) space.

## Count the shapes with Pascal's rows

Every row of that picture gave the same product. A shape always has one first position, `k` copies and `n - 1 - k` changes. So each shape can be filled in `m × (m - 1)^(n-1-k)` ways, and only the number of shapes is missing.

Build the shapes one position at a time. The newest position changes, and all the copies are among the earlier ones. Or it copies, and the earlier ones hold one copy fewer. No shape does both, so the two counts add up.

The picture fills one entry at a time. Watch the blue entries above it: those are the ones it adds.

<figure data-figure="rows"></figure>

These are the rows of Pascal's triangle, cut off after column `k`. Adding is safe with remainders, so every entry stays below the modulus.

It takes O(n × k) time, and O(k) space for one row. With `n` at 100,000 and `k` around half of that, it is billions of additions for a single entry. That is too slow.

## Factorials and modular inverses

We can count the shapes without building them. Line up all `n - 1` positions in any order. Let the first `k` in line copy and the rest change. Every shape comes up, but many line-ups give the same one.

Count both, then divide. The fourth example has 5 positions and 2 copies. Watch the line grow, then watch the repeats.

<figure data-figure="line-up"></figure>

So the number of shapes is `(n-1)! / (k! × (n-1-k)!)`. This is the binomial coefficient C(n-1, k).

### Dividing remainders

The factorials are huge, so we keep remainders after every multiplication. But a remainder can't simply be divided: the multiples we dropped are part of the sum.

Instead we multiply by the modular inverse, the number that undoes `× repeats`. The modulus `p` is prime, and for any number it doesn't divide, `p - 1` copies multiplied together leave 1. This is Fermat's little theorem. One copy is `repeats` itself, so the other `p - 2` undo it: the inverse is `repeats^(p-2)`. Repeated squaring works that out in about 30 rounds.

### Why it is correct

Each shape has `k!` orders for its copies and `(n-1-k)!` for its changes. So every shape is counted equally often, and the division is exact. Every factor in `repeats` is below `p`, so `p` never divides it and the inverse always exists.

The first position needs its own factor. It has no value before it, so it takes all `m` values. Leave that out and `n = 6, m = 3, k = 0` gives 32 in place of 96.

When `m` is 1, a change has 0 choices. The answer is then 0, unless every pair is equal. In that case the power is `0^0`, which must count as 1.

### Cost

The loops multiply about `2n` factors, and each power takes about 30 rounds at most. That is O(n + log p) time. Only a few numbers are kept, so it is O(1) space.
