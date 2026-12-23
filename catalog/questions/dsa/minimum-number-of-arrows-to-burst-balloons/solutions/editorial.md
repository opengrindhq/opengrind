## Shoot at the earliest end, scanning every time

One arrow can burst many balloons, but it can stand anywhere on the wall. Which place is best?

Don't ask that about the whole wall. Ask it about one balloon: the one that ends first. Some arrow has to burst it, and that arrow can't stand past its end. The picture below tries two places on the fourth example, with each balloon drawn as a bar.

<figure data-figure="slide"></figure>

Sliding the arrow right to that end never loses a balloon, because no other balloon ends sooner. It may gain some that start later. So shoot exactly there.

Then cross out every balloon the arrow bursts, and do the same with the rest. The picture below runs this, one arrow a step.

<figure data-figure="rounds"></figure>

It is correct, but every round reads all the balloons left to find the next end. If each arrow bursts only one, 100,000 balloons take about 5 billion reads. That is O(n²) time, with O(n) space for the balloons left.

## Sort by right end and shoot at each new end

The rounds need the balloons by right end, earliest first. So sort them that way once, and walk through.

Remember one number, `last_shot`, where the last arrow stands. A balloon that starts after `last_shot` has not been burst. Shoot at its end, and move `last_shot` there. A balloon that starts at or before `last_shot` is burst already.

Watch the shaded part in the picture below. A balloon that starts inside it needs no new arrow.

<figure data-figure="walk"></figure>

Making the choice that looks best now, and never going back, is called a greedy algorithm.

### Why it is safe

The start alone decides, because of the sort. Every balloon still to come ends at `last_shot` or later. If it also starts by `last_shot`, it must cover that point.

The count can't be beaten either. Each balloon that gets a new arrow starts after the arrow before it, which stands at the end of the last such balloon. So no two of them share a point, and each needs an arrow of its own.

### Near misses

Merging overlapping balloons into one stretch looks natural. The picture below runs it on `[[1, 4], [2, 6], [5, 8]]`.

<figure data-figure="merged"></figure>

Balloons can overlap in a chain without one point that is inside them all.

Another slip is testing `start >= last_shot`. Both ends count, so one arrow at 2 bursts `[1, 2]` and `[2, 3]`. The wrong test counts two.

In Java and C++, don't sort with `p[1] - q[1]`. The ends can be almost 2³² apart, which overflows a 32-bit integer and spoils the order. Compare the two ends instead.

### Cost

Sorting takes O(n log n) time. The pass after it does constant work for each balloon, so the sort decides the total. The sort may need up to O(n) extra space. The pass itself keeps only two numbers.
