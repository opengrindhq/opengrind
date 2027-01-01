## Try each place

A binary fraction is a sum of halves, quarters, eighths and so on, each used at most once. We know the sum. We don't know which places are in it.

So go through the places, starting with the largest. If the place fits in what is left of the number, write a 1 and take it away. If it doesn't fit, write a 0.

A place that fits must be used. All the places after 1/4 add up to less than 1/4, however many you take. Skip a 1/4 that fits, and the rest can never make up for it.

The picture below does this for 0.3125. The blue band is as high as what is left. Watch each column: one that stays inside the band is taken.

<figure data-figure="each-place"></figure>

Stop when nothing is left. That also keeps trailing zeros out of the answer.

The answer holds at most 32 characters, and `0.` uses two of them. So there is room for 30 digits. If something is left after 30, return `ERROR`.

This is correct and fast: at most 30 steps, so O(1) time and O(1) space. But it keeps two changing numbers, what is left and what the place is worth. We can do it with one.

## Double and carry

We made the places smaller to meet the number. Instead, make the number bigger and always look at the same place.

Doubling turns two halves into a one and two quarters into a half. So every binary digit moves one place left, just as multiplying by ten moves decimal digits. The picture below doubles 0.3125 twice.

<figure data-figure="shift"></figure>

The first digit after the point lands in the ones place. So it is 1 exactly when the doubled number has reached one.

Write that digit down. If it was a 1, subtract one, because that part is done. What remains is a number below one, and it holds the digits still to come. Do the same again.

The picture below runs this on the same number. The blue line is at one. Watch the columns that reach it: the part above the line is what the next step doubles.

<figure data-figure="double-up"></figure>

### Why it is exact

Decimals such as 0.1 often pick up small rounding errors in code. Here there are none. A double is stored in binary, so doubling it only changes its exponent. Subtracting one from a number between one and two is exact too.

So reaching zero really means that no digits are left.

### The traps

- **Reaching one counts.** At the last step above, the doubled number is exactly 1. Test with `>=`. With `>`, even 0.5 goes wrong and comes back as `ERROR`.
- **The limit is 30 digits, not 32.** The `0.` takes two characters. The test `one-past-limit` needs 31 digits, so its answer is `ERROR`.
- **Check what is left after the loop.** For 0.1 the digits run on well past 30. Returning the first 30 would give a number close to 0.1, but not equal to it.
- **Zero is special.** The loop never runs, so the answer would be `0.` with no digits. Return `0` first.

### Cost

The loop makes at most 30 passes, and each does constant work. That is O(1) time. The answer has at most 32 characters, so the space is O(1) too. With a limit of `k` digits, both would be O(k).
