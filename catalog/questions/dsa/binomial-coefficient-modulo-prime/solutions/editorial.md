## Pascal's triangle

The formula for the count is short, but its factorials are huge. We must drop whole `p`s as we go to keep the numbers small. The trouble is that dividing goes wrong once we do.

So first, a way that never divides. Look at the newest item. Either we leave it, and choose all `r` from the other items. Or we take it, and choose `r - 1` from the others. No group is in both cases, so the two counts add up.

The picture chooses 3 of 6 items, modulo 11. Each step adds one item and fills one row. Follow the purple entry: it adds the two blue entries above it.

<figure data-figure="triangle"></figure>

These rows are called Pascal's triangle. Adding is safe with remainders, so every entry can drop whole `p`s at once.

It takes O(n²) time and O(n) space, because each row needs only the row above. For 100,000 items that is about 5 billion additions, all to read a single entry. That is too slow.

## Product and modular inverse

Go back to the fraction, `n!` over `r! × (n - r)!`. Most of it cancels. To choose 3 of 6, `6!` over `3! × 3!` becomes `4 × 5 × 6` over `1 × 2 × 3`.

Let `k` be the smaller of `r` and `n - r`. Choosing which items to take is the same as choosing which to leave, so both give the same count. After cancelling, `k` factors are left above and `k` below.

The picture multiplies the two halves separately and drops whole 11s after each step. Watch the last step, where dividing stops working.

<figure data-figure="products"></figure>

The top leaves 10 and the bottom is 6. We can't divide them, but we can multiply by a number that undoes "times 6". That number is the modular inverse of 6: together with 6 it leaves 1.

The next picture shows why it always exists, and what it is. Watch the last row bring back the first one.

<figure data-figure="shuffle"></figure>

The first and last rows have the same product, and 11 doesn't divide it. So the ten extra 6s can only have multiplied it by 1.

Nothing here is special to 6 or 11. For a prime `p`, multiplying `p - 1` copies of any amount from 1 to `p - 1` leaves 1. This is Fermat's little theorem. So the inverse of `bottom` is `p - 2` copies of it, multiplied: `bottom^(p-2)`.

That could be a billion multiplications. Squaring cuts that to about 30 rounds. The last picture builds nine copies of 6 out of bricks, where each brick is worth two of those above it.

<figure data-figure="bricks"></figure>

This is called fast exponentiation.

### Why it is correct

The prime `p` is larger than `n`, so no factor below is a multiple of `p`. Their product isn't one either, because `p` is prime. So `bottom` is never 0, and it always has an inverse. When `r` is 0, both products stay 1 and the answer is 1.

The trap is dividing anyway. Take `n = 5`, `r = 2`, `p = 7`. There, `5!` is 120, which leaves 1. Integer division of 1 by `2! × 3!` gives 0, but the answer is 3.

In languages with fixed-size integers, use 64 bits and take the remainder after every multiplication. Two numbers near a billion already multiply to about 10¹⁸.

### Cost

The first loop runs `k` times. The second halves `p - 2` until it is 0. That is O(min(r, n - r) + log p) time. Only a few numbers are kept, so it is O(1) space.
