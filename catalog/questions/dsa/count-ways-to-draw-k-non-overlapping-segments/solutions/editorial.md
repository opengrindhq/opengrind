## Draw every set

The hard part is that segments may touch. Two of them can use the same point, so this is not simply a matter of picking points.

Start with the direct way. Draw the segments from left to right, and let each one start where the last one ended, or later. That rule allows a touch and never an overlap. Going left to right also means no set comes up twice in different orders.

The picture below draws 3 segments on 5 points. Watch the third segment once the second one ends at point 3.

<figure data-figure="every-set"></figure>

It is correct, because every start and every end gets tried. But 3 to 4 was worked out four times, once for each way to reach point 3. With `n` points there can be close to 4^n paths: each stretch is drawn or not, and each inner point either ends a segment or doesn't. That is O(4^n) time. Only the current set is stored, so space is O(k).

## Table of counts

How we reached a point doesn't matter, only how many ways there are to reach it. So store counts. Let `ways[drawn][last]` be the number of sets of `drawn` segments on points 0 to `last`.

Each such set is one of two kinds:

- Nothing ends at `last`. That count is the cell to the left.
- The final segment ends at `last`. It starts at some earlier point, and the other segments fit at or before that start.

For the second kind, add the row above over every earlier point. Moving one point right adds just one more cell to that sum. So keep it running in `ending`, and never add it up again.

In the picture below, purple is the cell being filled. Orange is the first kind and blue is the second.

<figure data-figure="table"></figure>

The blue cells run right up to `last - 1`, and each one includes sets that end exactly at the new segment's start. That is where touching is allowed.

This is dynamic programming with a running sum. It fills `k` rows of `n` cells, so it takes O(nk) time and O(nk) space.

## Shift the endpoints and choose 2k values

If no two segments could touch, we would pick `2k` different points and pair them up from left to right. Touching breaks that, because one point can be used twice. On 5 points, 3 segments would need 6 different points, so that count gives 0. The answer is 7.

So make room for the touches. Number the segments from left to right and move the i-th one right by `i - 1`. Each segment now sits one step further from the one before it. Two ends that shared a point become neighbours.

The picture below moves each of the seven sets. Watch the slot each row leaves empty.

<figure data-figure="moved"></figure>

### Why the counts match

The moved ends are `2k` different numbers. The largest possible is `n - 1` plus `k - 1`, so they lie in slots 0 to `n + k - 2`. That makes `n + k - 1` slots.

It works backwards too. Take any `2k` slots, pair them from left to right, and move the i-th pair back by `i - 1`. Neighbouring pairs were at least one slot apart, so after moving back they touch or leave a gap. They never overlap. Every choice of slots is exactly one set.

So the answer is the number of ways to choose `2k` slots out of `n + k - 1`. This is the binomial coefficient, written C(n + k - 1, 2k).

### Count the choices

Build it one slot at a time. A choice either leaves the new slot out or picks it. Those two counts are already in the row above. This is Pascal's rule.

<figure data-figure="choices"></figure>

The code keeps one row and updates it from right to left. Going left to right would read cells already changed in this pass, and use the same slot twice.

Two mistakes are common. Choosing from `n` slots forgets the touches: `n = 5, k = 2` gives 5 instead of 15. Skipping the modulo inside the loop lets the numbers outgrow 64 bits.

### Cost

There are `n + k - 1` passes over a row of at most `n + k` numbers. Since `k` is less than `n`, that is O(n²) time and O(n + k) space. The time is no better than the table's. The gain is the small memory and a formula: with modular inverses, C(n + k - 1, 2k) takes only about `2k` multiplications.
