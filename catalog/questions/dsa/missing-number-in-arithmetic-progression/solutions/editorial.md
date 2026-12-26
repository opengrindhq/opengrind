## Check every value from the left

One value is gone, and nothing marks the place where it was. We first need to know what each position should hold.

That takes the step. If `arr` has N values, the full progression has N + 1, so N steps lead from its first value to its last. Both ends are still in `arr`. So the step is `(last - first) / N`.

<figure data-figure="find-step"></figure>

Now position `i` should hold `first + i × step`. The simplest way is to walk from left to right and compare. Everything matches until the gap. At the first position that differs, the expected value is the missing one.

The picture below walks `arr = [4, 7, 10, 13, 16, 22, 25, 28]`.

<figure data-figure="walk"></figure>

This is correct, because no position is skipped. But a gap near the end makes us read almost every value. That is O(n) time, with O(1) space. The question asks for O(log n).

## Search for the first value that is ahead

The walk throws away what a match tells us. Look at how far each value is ahead of its expected value.

Before the gap, nothing has moved, so the difference is 0. After the gap, every value sits one position early. So each one is exactly one step ahead.

<figure data-figure="one-split"></figure>

The row splits once, and never switches back. So compare the value in the middle with its expected value:

- If they match, nothing is missing up to there. Rule out the middle and everything before it.
- If they differ, the gap is before the middle. Rule out everything after the middle, but keep the middle, which may be the first one ahead.

Each comparison rules out about half of the positions left. This is binary search. Watch the last step below: `lo` and `hi` meet on the first value that is ahead.

<figure data-figure="halve"></figure>

### Why it can't miss

Everything before `lo` has been shown to match. The value at `hi` is always ahead: the last one is, since the gap comes before it, and `hi` only moves onto a value that differed. So when they meet, that position is the first one ahead. The missing value is the one expected there, `first + lo × step`.

### Two traps

Reading the step from the first two values fails when the gap lies between them. On `arr = [1, 5, 7]` that gives a step of 4 and the answer 9. The real step is 2, and the answer is 3.

Dividing by N - 1 counts the steps between the values we see. On `arr = [0, 3, 9, 12]`, 12 / 3 gives a step of 4, and the answer comes out as 4. The full progression has 4 steps, so the step is 12 / 4 = 3, and the answer is 6.

### Cost

Each comparison halves the positions left, so the search takes O(log n) time. A list of 10,000 values needs at most 14. Only a few variables are kept, so it uses O(1) space.
