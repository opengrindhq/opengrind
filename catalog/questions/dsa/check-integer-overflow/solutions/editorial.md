## Multiply in a wider type

We want to know if `a × b` fits in 32 bits. But if we multiply in 32 bits and it doesn't fit, the result is already wrong before we can look at it.

Such a result **wraps**: it jumps from one end of the range round to the other. Its sign doesn't always give it away. `70000 × 70000` is 4,900,000,000, and it wraps to 605,032,704, which is positive and looks fine.

The simplest cure is more space. The product of two 32-bit integers always fits in a 64-bit one. So widen one number first, multiply, and compare the product with both ends of the range.

Two slips to avoid:

- **Widening too late.** In C++ and Java, `(long long)(a * b)` and `(long)(a * b)` multiply in 32 bits, then widen the damaged result.
- **Checking only the top.** `-65536 × 65536` is far below the lowest value, so it is outside the range too.

This takes O(1) time and O(1) space. Most real code does exactly this. But it needs a wider type. What if 32 bits are all we have?

## Add one copy at a time

A product is repeated adding: `5 × 600000000` is 5 copies of 600,000,000. We can add the copies one by one and check before each one.

The check must not overflow either. So don't ask whether `total + size` is too big. Work out the **room** left, `top - total`, and ask whether the next copy is larger than that. The room always fits in 32 bits.

The picture below runs this on the fourth example. Watch the gap between the last green column and the red line.

<figure data-figure="copies"></figure>

When the signs differ, the product is negative. The copies then go down from zero, toward the lowest value instead.

To add as few copies as possible, the code repeats the number that is further from zero. That takes O(min(|a|, |b|)) time and O(1) space. It can still mean tens of thousands of additions to answer a yes-or-no question.

## Check the bounds with division

The loop only found out how many copies fit under the line. Counting how many times one number fits into another is what division does.

So divide the top of the range by `b` and drop the fraction. That is the largest safe `a`. The picture below has the same columns and the same line, but no loop.

<figure data-figure="divide"></figure>

This misses nothing. With `b` fixed, each step of `a` away from zero moves the product further from zero. So once one value of `a` is outside, all the later ones are too, and a single limit separates safe from unsafe.

### Signs

If both numbers are negative, the product is positive and the top still decides. But the limit is now negative, so `a` is unsafe when it is **below** it. The next picture shows this case.

<figure data-figure="both-negative"></figure>

Dropping the fraction means rounding toward zero. C++ and Java do that by themselves. Python's `//` rounds down instead, so the Python code divides without the signs and puts the sign back.

If the signs differ, the product is negative, so divide the **lowest** value. Divide it by the negative number. The limit is then positive, and the positive number must not be above it.

### Zero and minus one

Two values need care before dividing:

- **Zero.** We can't divide by it. Any product with zero is zero, which fits.
- **Minus one.** The lowest value divided by `-1` is 2,147,483,648, one more than the top. So the division itself overflows in 32 bits. But multiplying by `-1` only flips the sign, and that fails for one number only: the lowest value.

### Cost

There is one division and a few comparisons, so this is O(1) time and O(1) space. Nothing in it needs more than 32 bits.
