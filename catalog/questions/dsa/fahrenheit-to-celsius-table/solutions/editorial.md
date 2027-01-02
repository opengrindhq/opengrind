## Count up to each Celsius value

Walking the range is easy. The hard part is the rounding, because it is easy to get wrong below zero.

First, say what rounding down means. The answer `C` is the largest whole degree that is not above `(F - 32) * 5 / 9`. Multiply both sides by 9 and the fraction is gone: `9 * C` must not be above `(F - 32) * 5`.

That can be found by counting. The coldest input is 1°F, and it gives -18. So start at -18 and go up one degree at a time, while one more still fits.

The picture below does this on the second example. Each line is one Fahrenheit value. Watch where each count stops.

<figure data-figure="count-degrees"></figure>

Each count stops at the last degree that fits, so every answer is right. But each value starts again from -18, and a hot one needs thousands of counts. For every value from 1 to 10,000, that is almost 28 million counts.

With `n` values and up to `d` degrees to count, this is O(n × d) time. The list of `n` strings takes O(n) space.

## Step through the range and floor each value

Dividing by 9 says at once how many nines fit in `(F - 32) * 5`. So one division replaces the whole count, as long as it rounds down.

The loop starts at `start`, adds `step` each time, and runs while the value is at most `end`. The picture below runs it on the fourth example. The ruler lists the whole degrees, with nine times each one under it. Watch which end of the gap is written.

<figure data-figure="round-down"></figure>

The products -30 and 30 mirror each other, but their answers are -4 and 3. Down is always to the left, on both sides of zero. This is called floor division.

### Where the near-miss breaks

Many languages have a quick way to drop a fraction. In C++ and Java, `/` on two integers does it. In Python, `int()` does. All of them cut toward zero, and below zero that means up.

<figure data-figure="cut-fraction"></figure>

Above freezing both ways agree, so a few warm tests won't show the mistake. On `start = 30, end = 34, step = 2`, cutting gives `30 -1`. The right string is `30 -2`.

Each language has its own way to round down:

- Python: `product // 9`.
- Java: `Math.floorDiv(product, 9)`.
- JavaScript: `Math.floor(product / 9)`.
- C++: divide, then subtract 1 if the product is negative and something is left over.

### Why it's correct

The loop visits exactly the values asked for: it starts at `start`, never skips a step, and stops before passing `end`. Each answer is the largest whole degree that fits, which is what rounding down means.

Multiply before dividing. Dividing `F - 32` by 9 first and rounding throws away a part that the 5 should have multiplied. At 200°F that gives 90, but the answer is 93.

### Cost

Each value takes one subtraction, one multiplication and one division. For `n` values that is O(n) time. The returned list holds `n` strings, so it is O(n) space, and nothing else grows.
