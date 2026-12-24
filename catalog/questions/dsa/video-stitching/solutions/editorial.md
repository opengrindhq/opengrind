## Try every set of clips

A long clip looks like a good pick. But if it starts too late, it leaves a gap before it. Whether a clip is worth taking depends on the others we take.

So the simplest way is to try whole sets: every clip alone, then every pair, then every three. The first set that covers the event is the answer, because every smaller set has already failed.

To check a set, sort its clips by start and keep `reach`, the end of the covered part. A clip that starts by `reach` may push it further. A clip that starts after `reach` leaves a gap, so stop.

<figure data-figure="every-set"></figure>

This is correct, but the number of sets doubles with every clip. Checking them all is O(2ⁿ × n log n) time, and O(n) space for the set being checked. With 100 clips, the worst case never finishes.

## Cover each prefix of the event

Many of those sets share the same beginning. Instead of building it again each time, remember the best way to cover each beginning.

Let `best[t]` be the fewest clips that cover `0` to `t`. Some clip must show the second just before `t`. Say that clip starts at `s`. Then the other clips only have to cover `0` to `s`, and we already know the cheapest way: `best[s]`. So `best[t]` is one more than the smallest `best[s]` among those clips.

Watch the step for 7. Two clips show the second just before it. The one that starts at 6 would need 2 clips before it. The one that starts at 2 needs only 1.

<figure data-figure="prefixes"></figure>

A box that no clip helps stays at infinity, which means "can't be covered". If the last box is infinite, the answer is -1. This is dynamic programming over time.

Each of the `time` boxes looks at every clip, so it takes O(time × n) time. The boxes take O(time) space.

## Furthest reach sweep

The boxes try every clip that could come last. We can do better by asking which clip should come next.

Say the cover runs from 0 to `covered`. The time just after `covered` must be shown by a clip that starts at `covered` or before. Of those clips, take the one that ends last. From `covered` on, it shows everything the others would, and maybe more.

First, only one clip matters for each start: the one that ends last. So `furthest[p]` keeps the furthest end of any clip that starts at `p`.

<figure data-figure="by-start"></figure>

Now walk along the event one point at a time. Keep `reach`, the furthest end seen so far. While the point is inside the cover, only update `reach`. When the point gets to `covered`, we need one more clip: count it, and move `covered` to `reach`.

<figure data-figure="sweep"></figure>

This is a greedy sweep over intervals: always extend with the usable interval that ends last.

### Why it gives the fewest

One clip that starts at 0 gets no further than 4 in the fourth example. Two clips with no gap get no further than 7. Each time we take a clip, the cover gets as far as that many clips ever can. So the first cover that gets to `time` uses the fewest.

### When there is no answer

Sometimes the walk gets to the end of the cover and `reach` is no further. Then no clip shows the time just after it, and the answer is -1.

<figure data-figure="gap"></figure>

### The near misses

It is tempting to take the first clip in the list that carries the cover on. That can waste a clip on a small gain.

<figure data-figure="first-fit"></figure>

Another slip is to look only at clips that start exactly where the cover ends. With `clips = [[0,5],[3,8]]` and `time = 8`, it finds none at 5 and returns -1. The answer is 2, because the second clip starts at 3.

### Cost

Each clip is filed once and each point is visited once, so it takes O(n + time) time. The list `furthest` has `time + 1` numbers, so it takes O(time) space.
