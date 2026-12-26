## Check every number

Some numbers count for more than one reason. Both 3 and 5 divide 15, but it may go into the total only once.

The simplest way is to test every number from 1 to `n`. If 3, 5 or 7 divides it, add it. The picture below walks `n = 12`.

<figure data-figure="scan"></figure>

It is correct because each number gets one test. At 15 the test passes for two reasons, but the code still adds 15 once.

The trap is the end of the range. A loop that stops at `n - 1` never reaches 12 here. It returns 40, not 52, and fails the test `twelve`.

The loop makes `n` passes, so the time is O(n). Only the total is kept, so the space is O(1). For 1,000 numbers that is plenty fast. For a billion, that is a billion tests.

## One sum for each divisor

We don't have to visit the multiples of a number to add them up. Take 7 and `n = 30`. The multiples are 7 times 1, 2, 3 and 4. So the picture below draws each one as a row of boxes worth 7. Watch what the grey copy does.

<figure data-figure="one-divisor"></figure>

For any divisor `k`, let `m` be `n / k`, rounded down. The sum of its multiples is `k × m × (m + 1) / 2`. A sum of numbers that rise by the same step is called an arithmetic series. The code works it out in `part(k)`.

Adding the sums for 3, 5 and 7 comes close, but the rows share some numbers. The picture below runs the code on `n = 30`. Watch 15, 30 and 21.

<figure data-figure="seven-sums"></figure>

Stop after `singles` and the code returns 340, not 274, and fails the test `thirty`. The extra 66 is 15 + 30 + 21.

### Why 105 goes back in

Up to 30, no number is shared by all three. The first one is 105. The picture below counts how often each kind of number is in the total.

<figure data-figure="every-kind"></figure>

So the answer is `singles - pairs + triple`:

- `singles` adds the sums for 3, 5 and 7.
- `pairs` holds the sums for 15, 21 and 35, the numbers that two divisors share.
- `triple` is the sum for 105, the numbers that all three share.

Adding, taking away what is shared, then adding back is called inclusion-exclusion.

Forget `triple`, and every test with `n` below 105 still passes. The test `two-hundred-ten` catches it: the total is 11760, not 12075. It is short by 105 + 210.

When `n` is 1 or 2, every `m` is 0, so the answer is 0.

### Cost

The code works out seven sums, whatever `n` is. That is O(1) time and O(1) space. At this size the loop is just as good in practice. The formula wins when `n` is very large.
