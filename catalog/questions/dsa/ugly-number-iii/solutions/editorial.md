## Test each number in turn

The multiples of one number are easy: the nth multiple of 3 is `3 × n`. With three numbers, their multiples mix, and some are shared. So there is no simple formula for the nth one.

The simplest way is to test 1, 2, 3 and so on. Count each number that `a`, `b` or `c` divides, and stop at the nth. The picture below walks the fourth example, with 2, 3 and 4.

<figure data-figure="test-each"></figure>

It is correct, because every smaller number was tested first. But it takes as many tests as the answer, which can be 2 billion. That is O(answer) time and O(1) space, which is too slow.

## Count up to a limit, then binary search

Look at the bottom row of that picture: how many ugly numbers there are up to each number. We can work out any entry of that row directly, without testing anything.

Up to 12 there are `12 / 2 = 6` multiples of 2, and one division each for 3 and 4. But some numbers are multiples of two or three of them. The picture below counts them again and again until each is counted once.

<figure data-figure="one-count"></figure>

The numbers that both `a` and `b` divide are the multiples of their least common multiple (LCM), the smallest number both divide. For 2 and 4 that is 4, not their product 8. So the count up to a limit `x` has three parts:

- Add `x / a`, `x / b` and `x / c`, each rounded down.
- Subtract `x` divided by the LCM of each pair, rounded down.
- Add `x` divided by the LCM of all three, rounded down.

This is called inclusion-exclusion.

A larger limit never has a smaller count. The picture below shows the count at each limit. Watch where the columns first reach the top of the orange band.

<figure data-figure="count-grows"></figure>

We want the first limit whose count reaches `n`. Keep two limits, `lo` and `hi`, with the answer always between them. Start them at 1 and 2 × 10^9. Then count at the middle limit, `mid`.

- If the count reaches `n`, the answer is `mid` or less. Move `hi` onto `mid`.
- If it doesn't, the answer is above `mid`. Move `lo` to `mid + 1`.

Stop when `lo` and `hi` meet. Halving a range of possible answers like this is called binary search on the answer.

### Why the answer is ugly

The count goes up only at an ugly number. The answer is the first limit where the count reaches `n`, so the count went up there.

That is why we can't stop as soon as a count equals `n`. In `mixed-small-pair` the count is 13 at 32, and still 13 at 33 and 34. Only 32 is ugly.

### Where the count goes wrong

Without the corrections, 6 counts twice in `overlap-trap`, and the search returns 6 instead of 9. Without the last part, 30 is not counted at all in `triple-overlap-trap`. The search then returns 32 instead of 30.

### Cost

Each count is seven divisions. Halving 2 billion limits takes at most 31 counts. The LCMs take one short loop each. So the time is O(log M), with M = 2 × 10^9, and the space is O(1). An LCM can reach 10^18, so keep it in a 64-bit integer.

## Start high at the nth multiple of the smallest

The search can start closer. Take the smallest of the three numbers. Its first `n` multiples are all ugly, so by `n × min(a, b, c)` there are at least `n` ugly numbers. The answer is never above that, so start `hi` there.

The picture below runs the search from there on the fourth example. It tested 12 numbers one by one before. Now four counts are enough.

<figure data-figure="halve-limits"></figure>

### Why nothing is missed

A limit is crossed out for one of two reasons. Its count is too small, or a smaller limit has enough. The answer is neither, so it stays. `mid` is always below `hi`, so every step shrinks the range.

### Cost

Let H be that first `hi`, and C the largest of the three numbers. The search takes about log H counts, and the LCMs take O(log C) steps. That is O(log H + log C) time and O(1) space. A small answer now takes a few counts instead of 31.
