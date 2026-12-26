## Try every subsequence

A value on its own doesn't tell you whether to take it. In `[2, 3, 5]` with `p = 10`, the 5 fits beside the 2 but not beside the 3. So the simplest way is to try every choice.

Each position is either taken or left out. Multiply the values you take, and count the products that are at most `p`. The picture below does this for the first example. Each column is one subsequence.

<figure data-figure="every-choice"></figure>

Nothing is missed, but `n` values make 2^n choices, and each one takes up to `n` multiplications. That is O(n · 2^n) time, with O(n) space for the current choice. With 1,000 values it would never finish.

## Count for each product

Many choices share the same product, and we don't need to know them one by one. Say 40 choices have product 7. A new 3 turns all of them into choices with product 21. The number 40 is enough to know that.

There are also few products to remember. Every value is at least 1, so a product never shrinks. Once it passes `p`, no later value can bring it back, and we can drop it. Only the products from 1 to `p` need a count.

So keep one count for each of them. Now a value `x` arrives. Every choice with product `v` is one of two kinds:

- It leaves `x` out, so the earlier values make `v`.
- It takes `x`, so the earlier values make `v / x`. This needs `v` to be a multiple of `x`.

No choice is both, so the two old counts add up to the new one. The picture below adds one value of the first example at a time. Watch the arrows: each carries a count to its new product.

<figure data-figure="counts"></figure>

The 1 in the first row is the empty choice, which takes nothing and has product 1. Every subsequence grows from it. It isn't a subsequence itself, so subtract 1 at the end.

Building each count from smaller ones already worked out is called dynamic programming.

### One row, from the limit down

Each row reads only the row above, so one row is enough. But the count for `v / x` must still be the old one when we read it.

For `x` above 1, that box sits to the left of `v`. So walk `v` from `p` down to `x`, and it hasn't changed yet. The picture below runs this on `[2, 2]` with `p = 4`.

<figure data-figure="down"></figure>

Walk upward instead, and box 4 reads a box 2 that this same 2 has just changed. The first 2 then pairs with itself, and the result is 5 instead of 3.

### Ones and values over the limit

A 1 keeps every product the same, so `v / x` is `v` itself and each count doubles. A value over `p` can't be in any subsequence that fits, so skip it. The second example, `[1, 1, 4]` with `p = 1`, has both.

<figure data-figure="ones"></figure>

### Equal values

It is tempting to remove repeated values first. The picture below tries that on `[2, 2]` again.

<figure data-figure="merged"></figure>

The other near-miss is to count only products below `p`. On `[4]` with `p = 4` that gives 0, but the answer is 1.

### Cost

Each value visits at most `p` boxes, so the time is O(n · p). At the limits that is a million small steps. The row takes O(p) space.

Thirty 1s already give more subsequences than 10^9 + 7. So take the remainder at every addition, or the counts overflow a 64-bit integer.
