## Write the bits out as text

Counting the `1` bits is easy. The catch is that positions are counted from the right, and we read text from the left.

The simplest start is to write `n` in binary as text and look at every digit. The text gives each digit an index, counted from the left. We need its position, counted from the right.

A digit's position is the number of digits to its right. With `length` digits, that is `length - 1 - index`. Once we have the position, a `1` adds one to the even count or the odd count.

The picture below runs this on `n = 13`, which is `1101` in binary. Watch the bracket: it covers the digits to the right, and its size is the position.

<figure data-figure="text-walk"></figure>

### The shortcut that fails

It is tempting to use the text index as the position. On `n = 13` that gives `[1, 2]` instead of `[2, 1]`.

The picture below tries it on `n = 8`, which is `1000`. The only `1` is at position 3, but this idea calls it position 0.

<figure data-figure="from-left"></figure>

The mistake can hide. When the number of digits is odd, as in `n = 20`, both ways of counting agree on which digits are even. The answer comes out right by luck.

### Cost

A number `n` has about `log n` binary digits. We write each digit once and read it once, so this is O(log n) time. The text takes O(log n) space.

Both the text and the sum for the position exist only because we started at the wrong end.

## Walk the bits from the lowest

The rightmost bit is always position 0, however long the number is. So start there and count up as we move left. No length is needed, and no text.

Two small operations do the walk:

- `n & 1` keeps only the lowest bit of `n`, so it is `1` or `0`.
- `n >>= 1` drops that bit and moves every other bit one place right.

After the move, the next bit is the lowest one. We add one to `position` each time, so we still know where the bit came from. Moving the bits like this is called a right shift.

The picture below runs it on `n = 13` again. The top row is the whole number, with each position marked even or odd. The row below it is what is left of `n` after each step.

<figure data-figure="bit-walk"></figure>

### Why it's correct

Each pass reads one bit and drops one bit, so no bit is skipped or read twice. `position` counts the bits dropped so far. That is how many stood to the right of the current bit, which is what its position means.

When `n` reaches 0, every bit left is a `0`. Stopping there can't miss a `1`.

A `0` still uses up a position, so `position` must go up on every pass. Suppose it went up only after a `1`. On `n = 20` the code would return `[1, 1]`, but the answer is `[2, 0]`. The same mistake passes on `n = 13` and `n = 99`, so those two examples won't show it.

### Cost

There is one pass for each binary digit, and each pass does a fixed amount of work. That is O(log n) time. For the largest `n` here, 1000, it is 10 passes. We keep two counts, a position and `n` itself, so it is O(1) space.
