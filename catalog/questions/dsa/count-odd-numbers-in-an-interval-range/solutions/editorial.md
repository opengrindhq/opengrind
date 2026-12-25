## Visit every number

Checking whether one number is odd is easy. The hard part is that the range can hold a billion of them.

Start with the direct way. Visit each number from `low` to `high`, and add 1 to the count when it is odd. The picture below runs this from 10 to 15.

<figure data-figure="one-by-one"></figure>

This is correct, because no number is skipped. It takes one visit for every number in the range: O(high - low) time and O(1) space. For 0 to 1,000,000,000, that is about a billion visits, which is too slow.

## Use only the two ends

Even and odd numbers take turns. So put each even number together with the odd number after it: 0 and 1, 2 and 3, and so on. **Every pair holds exactly one odd number, so counting pairs counts odd numbers.** One division gives the number of pairs, and we visit nothing.

The pairs start at 0, not at `low`. So we count twice:

- **Up to `high`.** From 0 to `high` there are `high + 1` numbers, because 0 is one of them. They make `(high + 1) // 2` pairs.
- **Below `low`.** From 0 to `low - 1` there are `low` numbers. They make `low // 2` pairs.

The first count holds every odd number we want, plus the ones below `low`. Subtract the second count, and only the range is left. Watch the crosses in the picture below: they take away 1, 3, 5, 7 and 9.

<figure data-figure="pairs"></figure>

A count that starts at 0 like this is often called a prefix count.

### Why rounding down is safe

Sometimes the last number has no partner. We start at 0, so a number left over is always the even one of its pair. Rounding down drops it, and no odd number is lost. The picture below shows this on `low = 7`, `high = 7`, where 6 is left over.

<figure data-figure="split-pair"></figure>

An even `high` works the same way. From 0 to 8 there are 9 numbers: 4 pairs, with 8 left over. The odd numbers are 1, 3, 5 and 7, so 4 is right. When `low` is 0, nothing lies below it, and the second count is 0.

### Two ways to lose an odd number

It is tempting to take half of the range's length. That pairs the numbers from `low`, and `low` can be odd. On `low = 21`, `high = 27`, the number left over is 27, which is odd.

<figure data-figure="half-the-length"></figure>

The other slip is `high // 2 - low // 2`. It forgets that 0 is one of the numbers, so an odd `high` is never counted. On `low = 7`, `high = 7`, it returns 0.

<figure data-figure="ends-halved"></figure>

### Cost

There are two divisions, one addition and one subtraction, however wide the range is. That is O(1) time and O(1) space.
