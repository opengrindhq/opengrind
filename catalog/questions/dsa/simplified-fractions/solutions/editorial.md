## Keep numerators that share no factor with the denominator

Listing fractions is easy: two loops give every numerator and denominator. The hard part is that one value has many spellings. `1/2`, `2/4` and `3/6` are all the same number, and only the first belongs on the list.

We could keep every value seen so far and look each new one up. But the two numbers alone already tell us what to do.

A fraction can be written with smaller numbers exactly when some number above 1 divides both its numerator and its denominator. So find the largest number that divides both. If it is 1, keep the fraction. If it is more, skip it.

The picture below tests all ten pairs for `n = 5`. Watch the cell for `2/4`, the only one that doesn't hold a 1.

<figure data-figure="each-pair"></figure>

That largest number is called the greatest common divisor, or gcd. Two numbers with a gcd of 1 are called coprime. Most languages have a gcd function. Euclid's method is short to write if yours doesn't. Replace the pair `a, b` with `b, a % b` until `b` is 0, and `a` is the gcd. For 4 and 6 the pairs are `4, 6`, then `6, 4`, `4, 2` and `2, 0`, so the gcd is 2.

### Why testing for 2 isn't enough

`2/4` is skipped because both numbers are even. It is tempting to test only that. The picture below runs that shortcut on the test `six-trap`. Watch the last row.

<figure data-figure="even-only"></figure>

The shared factor can be 3, or 5, or any other number. The gcd covers them all in one test.

### Why it's correct

Now run the gcd version for `n = 8`, one denominator at a time. Each orange cell shows the smallest form of the fraction we skip. Find that same fraction in green, further up.

<figure data-figure="by-row"></figure>

Skipping loses nothing. Dividing by the gcd gives the same value with a smaller denominator, so that form is within the limit too. It shares no factor, so we keep it when we reach its own row.

Keeping repeats nothing. Each value has only one form that can't shrink, so no two kept fractions are equal.

The loops start at denominator 2, and each numerator stays below its denominator. That keeps every fraction under 1. For `n = 1` the loop never runs, and the list is empty.

### Cost

There are `n(n - 1) / 2` pairs, which is 4,950 for `n = 100`. Each gcd takes up to about log n divisions, so the time is O(n² log n).

The list itself takes O(n²) space, because about six in ten pairs are kept. Beyond the list we store only a few numbers.
