## Rebuild both slopes for every top

We don't know which value is the top. And we don't know which values to remove on the way up to it, or on the way down.

Removing the fewest values means keeping the most. So look for the largest mountain, and subtract its size from `n`.

Suppose we knew the top. The values kept before it form a climb, a strictly rising run that ends at the top. Those kept after it form a fall, a strictly falling run that starts there. Neither side affects the other, so make each as long as possible. The top is in both, so the mountain keeps `climb + fall - 1` values.

We don't know it, so try every value but the first and last. A value can follow any earlier, smaller value, so its longest climb is one more than the longest among those. The picture below works out the climbs for each top of the first example.

<figure data-figure="rebuilt"></figure>

Watch the rows: each one repeats the row above and adds one number. The falls repeat too. Each top compares about n² pairs, so the time is O(n³). The space is O(n). With 1,000 values that is too slow.

## Save each side once

The longest climb to a value doesn't depend on which top we try. So work it out once and save it. Building each answer from smaller saved answers is called dynamic programming.

Call the longest climb that ends at a value `up`. Watch the green cells below: each new `up` is one more than the largest of them. The second 4 is not helped by the first, since equal is not smaller.

<figure data-figure="climbs"></figure>

A fall is the same idea in a mirror. Call its length `down`, and work from the right end, where the next values are ready first.

<figure data-figure="falls"></figure>

Now each top only needs its two saved numbers. Both must be at least 2, or one side of the top is empty.

<figure data-figure="tops"></figure>

The top 9 keeps the most, 4 of 6 values, so we remove 2.

### Why it is right

Take any mountain and look at its top. Its climb is no longer than `up` there, and its fall no longer than `down`. So no mountain beats the size we compute for that top. And each size is real: join the two runs and you have a mountain that large.

Working out `up` and `down` compares every pair of values once for each, so the time is O(n²). The space is O(n).

## Binary search on the smallest tails

To place a new value, we don't need every earlier value. We need the longest run it can extend.

Of two rising runs of the same length, the one that ends lower lets more values follow. So for each length, keep only the smallest last value, its tail. The tails rise with the length, so a binary search finds the first tail that isn't smaller than the new value `x`. Any tail before it is smaller, so `x` extends that run, or starts one if there is none.

The place of `x` among the tails gives its length. Then `x` takes that place, or adds a new tail when it is bigger than them all.

Falls need no new code. Read the list backwards, and every fall is a climb. Then reverse the lengths, so they line up with `nums` again. The picture below makes both passes.

<figure data-figure="smallest-tails"></figure>

The first pass gives `up`, the same numbers as before. The second gives `down`, backwards. Joining them at each top hasn't changed.

### The traps

Keeping every smaller value on both sides ignores their order. The picture below runs that on `[2, 1, 3, 2, 1]`.

<figure data-figure="dips"></figure>

Letting equal values follow each other breaks "strictly". On `[4, 6, 6, 5, 2]` it removes nothing, but one 6 must go, so the answer is 1.

Letting the first value be a top breaks `[5, 4, 3, 2, 1, 2, 1]`. The long fall from 5 has no climb before it. The answer is 4, not 2.

### The cost

Each value does one binary search in each pass, over at most `n` tails. So the time is O(n log n). The space is O(n), for the tails and the two lists of lengths.
