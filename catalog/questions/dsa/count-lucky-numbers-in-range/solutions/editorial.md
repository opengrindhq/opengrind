## Check every number

Testing one number is easy. The trouble is how many there are: the range can hold 10^12 of them.

Start with the direct way. For each `x` from `l` to `r`, work out its root and divide. If nothing is left over, count it.

The picture below runs this from 5 to 13. Watch which numbers turn green: 6 and 8, then 9 and 12.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped. But it visits every number in the range. That is O(r - l + 1) time and O(1) space, far too slow for 10^12 numbers.

## Count by root

Neighbouring numbers often share a root. All of 9 to 15 have root 3, for example. So put the numbers in rows, one row for each root.

The row for root `s` starts at `s × s`. It ends just before the next square, `(s + 1) × (s + 1)`, so its last number is `s × s + 2s`.

Lucky numbers in that row are the multiples of `s`. The first is `s × s`, and the others follow `s` apart: `s × s + s` and `s × s + 2s`. The next one would be `s × s + 3s`, which is never below the next square. So every row holds exactly three.

The picture below shows the first four rows, then their lucky numbers.

<figure data-figure="rows-by-root"></figure>

Now count the lucky numbers from 1 up to some `n`. Say the root of `n` is `root`. The `root - 1` rows above it are complete, so they give `3 × (root - 1)`. The row of `root` may be cut short by `n`, so compare its three lucky numbers with `n` one by one.

A range that starts at `l` takes two of these counts. Count up to `r`, then take away the count up to `l - 1`. What is left is the lucky numbers from `l` to `r`. Subtracting two counts that both start at 1 is called a prefix count.

The picture below does this for 5 to 13. Watch the last row of each count, where 15 is past 13, and 6 and 8 are past 4.

<figure data-figure="count"></figure>

### Why it's correct

Every positive integer has one root, so it sits in exactly one row. No lucky number is missed or counted twice. The second count holds exactly the lucky numbers below `l`, and the first count holds them too, so taking it away removes those and nothing else.

Checking only the square in the last row is a near miss. From 2 to 15 it finds 9 but not 12 or 15, and returns 6 where the answer is 8.

When `l` is 1, the second count goes up to 0. There is nothing to count, so it returns 0 before looking for a root.

A square root in floating point can be off by one for large numbers. The C++, Java and JavaScript code nudges it until `root × root <= n` and the next square is past `n`. Python's `math.isqrt` is exact.

### Cost

Each count takes one square root and three comparisons, however large the range is. That is O(1) time and O(1) space.
