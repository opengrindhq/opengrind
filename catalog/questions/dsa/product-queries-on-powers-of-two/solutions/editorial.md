## Multiply the range for every query

The question hides its list. We get `n`, and we have to find the powers before we can multiply any of them.

Binary gives them to us. Bit `i` of `n` is worth `2^i`, and the bits that are 1 add up to `n`. No other choice is shorter. Any repeated power could be merged, since two copies of 4 make one 8. Read the bits from the lowest up, and the powers come out smallest first.

Then take each query on its own. Start from 1 and multiply by every power from `left` to `right`, taking the remainder after each step.

The picture below does this for `n = 90`, whose powers are 2, 8, 16 and 64. Each line of the grid is one query. Watch the second and third lines: every power they use turns orange, because the first query has already multiplied by it.

<figure data-figure="every-range"></figure>

It is correct, because every power in the range is multiplied in. An `n` up to 10^9 has at most 29 powers, so 100,000 queries cost at most 2.9 million multiplications. That passes here. But each query still pays for the length of its range: O(log n + q log n) time for `q` queries. The list of powers takes O(log n) space.

## Prefix sums of the exponents

These are not just any numbers. Each one is 2 with an exponent, and multiplying powers of two adds their exponents: 8 × 16 is `2^3` × `2^4`, which is `2^7`. So a query never needs the powers. It needs the sum of the exponents in its range.

The exponents are even easier to find than the powers. If bit `i` is 1, its exponent is `i`. The picture below reads the bits of 90 and keeps the exponents.

<figure data-figure="read-bits"></figure>

Adding up a range of exponents for each query would be as slow as before. So we add them up once, before any query, and store the total at every index. `totals[k]` is the sum of the first `k` exponents.

The next picture fills it in. Watch where each total lands: one index to the right of the exponent it just added.

<figure data-figure="add-up"></figure>

Now take a query `[left, right]`. `totals[right + 1]` adds every exponent up to and including index `right`. The ones before `left` don't belong, and `totals[left]` is exactly their sum. Subtract, and the range's exponent is left.

<figure data-figure="subtract"></figure>

Stored totals like these are called prefix sums, because each one sums the front part of the list.

### Turning the exponent into an answer

The exponent can reach 408, and `2^408` fits in no ordinary integer. So we compute the power modulo 10^9 + 7 by repeated squaring, called fast modular exponentiation. For exponent 13, which is 8 + 4 + 1, we square to get `2^1`, `2^2`, `2^4` and `2^8`. Then we multiply `2^8`, `2^4` and `2^1`. Each step takes a remainder, so the numbers stay small. Python's `pow(2, exponent, MOD)` does this for us.

### Why it's correct

The exponents up to `right` split into two groups: those before `left`, and those in the range. Taking the first sum from the whole leaves the second. The leading 0 makes this work when `left` is 0.

### The trap: storing products

Why not store products and divide? The products must be stored modulo 10^9 + 7, and a remainder can't be divided like the real product. The picture below tries it on `n = 805306368`, the sum of two large powers.

<figure data-figure="divided"></figure>

The exponent totals avoid this. They stay at 408 or less, so they are exact, and exact numbers can be subtracted.

### Cost

Reading the bits and storing the totals takes O(log n). Each query is one subtraction and at most nine squarings, because 408 fits in nine bits. We count that as constant, so the time is O(log n + q). The totals take O(log n) space.
