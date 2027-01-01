## Try every shift

Some rows can be sorted by shifting and some never can. Nothing in the task says which kind we have.

The simplest way is to try. After `n` right shifts, every value is back where it began, so only 0 to `n - 1` shifts need a look. Build the row for each count, going up from 0, and read along it. The first row in order gives the fewest shifts. If no row is in order, the answer is `-1`.

The picture below does this on the fourth example, `[6, 8, 11, 2, 5]`. Watch for the row with no red.

<figure data-figure="every-shift"></figure>

It is correct, because no count is skipped. There are up to `n` rows, and each takes up to `n` steps to build and read. That is O(n²) time, and O(n) space for the shifted row. With at most 100 values it is fast enough, but it reads the same neighbours again and again.

## Count the drops around the ring

Picture the row as a ring, where the last value leads back to the first. A shift doesn't change the ring. It only changes where we start to read.

Each row reads every arrow of the ring but one: the arrow from its last value back to its first. Call an arrow a drop when it goes from a bigger value to a smaller one. The picture below tries every shift of a ring with two drops. Watch the crossed arrow.

<figure data-figure="one-hidden"></figure>

**A shift can hide one drop, never two.** So we don't need to build any rows. Go round the ring once, count the drops and remember where the last one was.

The next picture does this on the fourth example. With one drop, the sorted row has to start just after it. The values from there to the end must all come round to the front, and each right shift brings one. That makes `n - 1 - at` shifts, where `at` is the position of the drop.

<figure data-figure="count"></figure>

### Why it is correct

- **Two or more drops:** each shift leaves out one arrow, so a drop stays in every row. The answer is `-1`.
- **One drop:** the row that starts just after it leaves out only that arrow. Nothing else falls, so the row is sorted. Any other start keeps the drop, so no smaller count works.
- **Already in order:** the one drop is the arrow from the end back to the front. Then `at` is `n - 1`, and the formula gives 0.
- **A single value:** its arrow leads back to itself, so there is no drop. The code starts `at` at `n - 1`, which gives 0 again.

### The arrow back to the front

It is easy to compare only the neighbours inside the row. On the second example, `[7, 9, 10, 2, 6, 8]`, that finds one drop and returns 3. But three shifts give `[2, 6, 8, 7, 9, 10]`, which is not sorted. The picture below shows the drop it misses.

<figure data-figure="second-drop"></figure>

In code, the value after position `i` is at position `(i + 1) % n`. The remainder turns `n`, one past the end, back into 0.

### Cost

Each of the `n` arrows is checked once, so this is O(n) time. Only the count, the drop's position and a few single values are kept, so it is O(1) space.
