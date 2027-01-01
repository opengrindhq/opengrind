## Sort, then compare neighbours

When you read a number, its other copy could be anywhere in the list. So the hard part is knowing where to look for it.

The easiest place to look is right beside it. But in the list as given, the copies need not touch. The picture below compares neighbours in `[0, 1, 0, 1]`, where both numbers repeat. Watch the answer stay empty.

<figure data-figure="unsorted-neighbours"></figure>

Sorting fixes this. In a sorted copy, nothing can stand between two equal values, so the copies of a repeated number end up side by side. Now one pass over the neighbours finds them.

The picture below does this on the second example. When two neighbours differ, the smaller one has no copy further right, because every later value is bigger than it.

<figure data-figure="sorted-neighbours"></figure>

The loop must reach the last pair. In this example the last pair is the two 4s, so a loop that stops one pair early returns only `[1]`.

**Cost.** Sorting `n + 2` values takes O(n log n) time, and the pass after it takes O(n). The sorted copy takes O(n) space. That is fast enough here, where `n` is at most 100. But sorting does more than we need: it puts every value in order, and we only asked which ones repeat.

## Remember what you have passed

We don't need the two copies side by side. When we reach the second copy, we only need to know that the first one has gone by.

So keep the values we have passed in a hash set, a collection that answers "is this value in here?" in about one step, however much it holds. For each value, ask the set first:

- **Not there:** this is the first copy. Add it to the set.
- **Already there:** this is the second copy. Report it.

The picture below walks the second example once. Watch what happens at the second 4: it does not touch the first 4, but the set remembers it.

<figure data-figure="seen-set"></figure>

### Why it's correct

A value gets into the set only when we pass it. So a value found there must have come earlier, and nothing is reported by mistake. Every first copy joins the set, so every second copy finds it, and no repeat is missed. No value appears three times, so each repeated number is reported once.

The order of the two steps matters. Add a value before asking about it, and it finds itself. On `[2, 2, 0, 1, 0]` that mistake reports all five values.

It is also easy to stop too soon. The first repeat is only half of the answer, so keep walking until both are found. On `[0, 0, 1, 1]`, returning at the first repeat gives `[0]` and misses the 1.

### Cost

There are `n + 2` values, and each needs one question to the set and at most one addition. Each takes constant time on average, so the walk is O(n) time on average. The set ends up holding all `n` different values, so it takes O(n) space.
