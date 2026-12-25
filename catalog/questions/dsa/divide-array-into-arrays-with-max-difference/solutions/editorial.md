## Sort, then cut into groups

Any three values could form a group, so the hard part is knowing which three belong together.

The direct way is to try every split. Six values have only 10 splits, but 30 values have more than a billion billion. That is far too slow for 100,000 values.

Look at the smallest value instead. It must be in some group. What matters there is the group's **span**, its largest value minus its smallest. The smallest value is already fixed, so its group is narrowest with the two values nearest to it: the next two smallest.

That choice never spoils the rest. The picture below shows why. It starts from a split that works and trades two values, and both groups still fit.

<figure data-figure="trade"></figure>

So nothing has to be tried and undone. Group the three smallest values, set them aside, and do the same with what is left. Sorting the values once puts every group side by side: the first three, the next three, and so on.

The next picture runs this with `k = 2`. Watch the top row too: 1, 2 and 3 start out far apart.

<figure data-figure="cut"></figure>

Making the choice that is best now, and never undoing it, is called a **greedy** algorithm.

### When no split works

If one group is too wide, we stop and return an empty list, even when earlier groups were fine. The picture below shows it on example 2.

<figure data-figure="too-wide"></figure>

### Why it's correct

Take any split that works. If the smallest value is missing one of the next two smallest, trade it in for a group-mate that isn't one of them.

The value that comes in is no larger than the one that goes out, so the first group gets no wider. The value that goes out fits in the other group too. It is within `k` of the smallest value of all, so it is within `k` of every smaller value. And it is no smaller than the value it replaces, so it is no further from the larger ones.

After at most two trades, the first group is the three smallest values. Repeat on the values left, and the split becomes ours. So if any split works, ours does too. This is called an **exchange argument**.

### The traps

**Checking only the gaps.** Two small gaps can add up to a wide group. The picture below shows it on `1, 2, 4` with `k = 2`.

<figure data-figure="gaps"></figure>

**Skipping the sort.** On `[5, 1, 6, 2, 3, 7]` with `k = 2`, the first three values as given are 5, 1 and 6. They span 5, so this version returns an empty list. But `[1, 2, 3]` and `[5, 6, 7]` both fit.

**Refusing a span equal to `k`.** The limit is "at most `k`", so in example 3 a span of exactly 20 is fine.

### Cost

Sorting takes O(n log n) time, and the cut after it looks at each value once, O(n). The total is O(n log n) time. The sorted copy and the groups take O(n) space.
