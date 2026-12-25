## Keep the best number and scan once

"Closest to zero" ignores the sign, but a tie does not. That is where this small question goes wrong.

A number's distance from zero is the number without its minus sign, called its absolute value. In `[-3, 4, -8, 9]` the distances are 3, 4, 8 and 9. So -3 is the answer, although it is neither the smallest number nor the largest.

One way is to check each number against every other, and return the one that never loses. With 1,000 numbers that is about a million comparisons. Most of them are wasted, because they look again at numbers that have already lost.

A number that loses once can never be the answer: the number that beat it is still in the list. So one number is enough to remember, the best so far. A thousand comparisons then do the work of a million.

Start with the first number as the best. For each number, compare its distance with the best's:

- **Closer.** It becomes the best.
- **Equally close.** It becomes the best only if it is larger.
- **Farther.** Skip it.

The picture below runs this on `[7, -2, 2]`. Watch the blue band, which reaches as far each side of zero as the best so far.

<figure data-figure="scan"></figure>

The band can shrink but never grow. The next picture shows the numbers it rules out, on the second example.

<figure data-figure="outside"></figure>

### Why it is correct

After each step, the best beats or equals every number read so far. The first number makes this true. Every later number either replaces the best or loses to it. When the list ends, that covers every number.

Only two different numbers can tie: a number and its negative. The larger is the positive one, so comparing the two numbers settles it. A repeat of the best changes nothing.

### Three ways to get it wrong

- **Keeping the first of a tie.** This happens when the best is replaced only by a closer number. On `tie-with-zero-free-list` it returns -2 instead of 2.
- **Keeping the smaller of a tie.** On `pair-plus-minus` the list is `[4, -4]`. This returns -4, but the answer is 4.
- **Starting the best at 0.** No number is closer than 0, so the best never changes. On `one-value` the list is `[-7]`, and this returns 0, which isn't in the list. Start with the first number instead.

The picture below shows the first of these.

<figure data-figure="tie-kept-first"></figure>

### Cost

Each number is read once, so this takes O(n) time. We can't skip any, because the one we skip could be the closest. Only the best and two distances are kept, however long the list is, so the extra space is O(1).
