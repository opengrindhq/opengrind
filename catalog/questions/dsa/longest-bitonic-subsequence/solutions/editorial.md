## Try every subsequence

The kept elements must rise to one top, then fall. But the array doesn't say which element is the top, or which ones to skip.

The plain way is to try every choice. Each element is kept or dropped, so `n` elements give 2^n choices. For each one, climb while the kept values rise, then go down while they fall. If that reaches the end, the choice is bitonic, and we remember the largest size.

This is correct, since every subsequence is one of the choices. But each extra element doubles the count, and the array can hold 1,000. Each check takes up to `n` steps, so the time is O(2^n · n). The space is O(n), for the choice being checked.

## Longest rise and longest fall at every element

Suppose we already knew the top. The kept elements before it form a rising run that ends at the top. The kept elements after it form a falling run that starts there. Neither side affects the other, so we can make each one as long as possible on its own.

We don't know the top, so we try every element as the top. For that we need two numbers for each element:

- `rise`: the longest strictly rising run that ends there.
- `fall`: the longest strictly falling run that starts there.

### Measure the rises

An element can follow any element to its left that is strictly smaller. So its `rise` is one more than the largest `rise` among those. With none, it is 1, the element alone.

The picture below fills `rise` for the first example. Watch the green cells: each new `rise` is one more than the largest of them.

<figure data-figure="rises"></figure>

Building each answer from smaller answers already worked out is called dynamic programming.

### Measure the falls

A fall is the same idea in a mirror. The next element must be to the right and strictly smaller. So we work from the right end, where those answers are ready first.

<figure data-figure="falls"></figure>

### Join them at the top

For each element, add its two numbers. The top is in both runs, so take one off: `rise + fall - 1`. The largest result is the answer.

The picture below tries every top. Watch the green length: 8 wins, because it has both a long way up and a long way down.

<figure data-figure="tops"></figure>

### Why it is right

Take any bitonic sequence and look at its top. Its left part is no longer than `rise` there, and its right part no longer than `fall`. So no sequence beats the length we compute for that top. And each length is real: join the two runs and you have a sequence that long.

A sequence that only rises has its top at the end, where the fall is the top alone. One that only falls has its top at the start. Neither needs a special case.

### The traps

Letting equal values follow each other breaks "strictly". The picture below measures the rises that way on `[1, 2, 2, 1]`. Watch the second 2.

<figure data-figure="equal-values"></figure>

Measuring only the rises misses the way down. On `[10, 6, 2, -4, -9]` it returns 1, but the whole array falls, so the answer is 5.

Forgetting to take one off counts the top twice. On `[-3, 8]` that gives 3 from an array of two.

### The cost

Each element looks at every element to its left once, and at every element to its right once. That is about n² looks in all, so the time is O(n²). For 1,000 elements it is about a million. The space is O(n), for `rise` and `fall`.
