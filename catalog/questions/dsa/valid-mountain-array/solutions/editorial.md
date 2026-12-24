## Climb, then descend

It is easy to see a mountain in a drawing. Code sees only one value and the next, so it needs a rule for every step.

The slow way is to try every position as the peak. For each one, check that the values rise up to it and fall after it. That is correct, but it reads the same slopes again for each position. With 10,000 values, it can take about 50 million steps, which is O(n²) time.

We don't need to try them all, because the list has only one position that could be the peak. Climb from the left while the next value is higher. Every position we leave has a higher value after it, so it isn't the peak. Where the climb stops, the next value isn't higher, so no later position can be the peak either: the rise to it would have to cross that step.

So the walk has two parts:

1. **Climb** while the next value is higher. Where it stops is `peak`.
2. **Descend** from there while the next value is lower. Where it stops is `end`.

The list is a mountain when `peak` is neither the first nor the last position, and `end` is the last one.

The picture below walks `[5, 8, 6, 3, 1]`. Watch the row of positions under the values: one is left when the climb stops.

<figure data-figure="one-mountain"></figure>

### When the fall breaks

Now take `[1, 5, 3, 4, 2]`. Its highest value, 5, is inside the list. Checking only that would return `true`. The picture shows why the slopes matter too.

<figure data-figure="second-climb"></figure>

The step from 3 to 4 goes up again. The walk doesn't start a new climb there, because 5 was the only possible peak.

### When two values are equal

Both comparisons are strict: higher, or lower, never equal. On `[1, 3, 3, 1]`, the climb stops at the first 3. The next value isn't lower, so the fall can't take even one step, and the answer is `false`.

The picture below shows the mistake: a walk that also accepts equal values.

<figure data-figure="level-step"></figure>

### When one side is missing

The check on `peak` handles lists with only one slope. On `[1, 2, 3]`, the climb reaches the last position, so there is no fall. On `[5, 4, 3, 2, 1]`, it never leaves the first position, so there is no climb. Without the check, both would return `true`, because the walk still finishes at the last position.

The same check covers lists of one or two values. Their climb always stops at the first or the last position.

### Why the answer is right

If the code returns `true`, the walk itself is the proof. Every step up to `peak` rose, every step after it fell, and both sides have at least one step. If the list is a mountain, the climb stops exactly at its peak, and the fall then runs to the end. So no mountain is missed.

### Cost

The two loops share one walk from left to right, and it never turns back. Each step does constant work, so this is O(n) time. It keeps only two positions, so it is O(1) space.
