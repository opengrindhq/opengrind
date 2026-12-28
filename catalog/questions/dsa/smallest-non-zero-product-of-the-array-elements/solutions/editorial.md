## Multiply pair by pair

There are far too many ways to swap digits to try them all. So look at what a swap can't change.

A swap takes a 1 from one entry and gives it to another, in the same column. One entry drops by exactly as much as the other grows. So their sum stays the same.

Now pair each entry with its opposite: the entry with the other digit at every position. For `p = 3`, 2 is `010` and 5 is `101`. Together they have one 1 in each column, so every pair adds up to the largest entry, 7. The largest entry has no partner, because its opposite would be 0. It stays.

With a fixed sum, the more lopsided the split, the smaller the product. Think of 3 × 4 as three rows of four. Going to 2 × 5 takes away a row of four and adds only a column of two. No entry may reach 0, so the most lopsided split is 1 and everything else.

The picture below does this for each pair of `p = 3`. Watch the row "becomes" fill up with 1s and 6s.

<figure data-figure="opposite-pairs"></figure>

The code keeps only the remainder of `product` after each multiplication. That gives the same final remainder. To see which of a pair's two products is smaller, it compares the true products, not remainders.

There are `2^(p-1) - 1` pairs, so this takes O(2^p) time and O(1) space. For `p = 60` that is over 500 million billion pairs, far too many to visit.

## Keep the largest and pair the rest

Every pair gives the same number: 1 times `largest - 1`. So there is no need to visit the pairs, only to count them. The answer is `largest`, times `pairs` copies of `largest - 1`.

Equal copies make equal pairs of copies. Work out `base × base` once, and it stands for every pair, so about half as many copies are left. A copy with no partner goes into `result` first.

The picture below does this for `p = 4`, where 7 copies of 14 are needed.

<figure data-figure="square-pairs"></figure>

Seven copies took three rounds. This is called fast exponentiation, or repeated squaring. Python's built-in `pow` does the same when you give it the modulus.

### Why it is right

Inside a pair, nothing beats 1 and `largest - 1`. Could swaps between different pairs do better? They can't, and two facts that no swap changes show why.

- The total of the whole array stays the same. With a fixed total, the product is smallest when entries sit at their lowest or highest possible values.
- The number of entries ending in 0 stays the same: `pairs` of them. Such an entry is at least 2 and at most `largest - 1`.

Our array has every entry ending in 0 at its highest. Of those ending in 1, one is at its highest, `largest`, and the rest are at 1. Suppose an entry ending in 0 sat at 2 instead. The total is fixed, so an entry now at 1 would have to rise to `largest - 2`. Those two would give 2 × (`largest - 2`), which is never less than 1 × (`largest - 1`). For `p = 3`, trying every array that swaps can reach gives 1512 too.

### The traps

**Forgetting the largest entry.** It has no partner, but it is still a factor. Without it, `example-4` returns 216, and the answer is 1512.

**Counting one pair too many.** Half of the `2^p` patterns is `2^(p-1)`, but one of those pairs would be the largest entry with 0. On `one-bit` that mistake returns 0, and the answer is 1.

**Losing digits.** Two remainders multiplied can pass 10¹⁸. In C++ and Java that needs a 64-bit integer. A JavaScript number is exact only up to about 9 × 10¹⁵, so that code uses BigInt. A 32-bit product already goes wrong on `five-bits`.

### Cost

Each round halves the copies left, and there are `2^(p-1) - 1` of them. That takes `p - 1` rounds, so it is O(p) time. Only a few numbers are kept, so it is O(1) space.
