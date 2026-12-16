## Measure every pair

Every tank has two walls, but we don't know which two are best. A wide tank may be shallow. A deep one may be narrow.

The simplest way is to measure them all. For walls at positions `i` and `j`, the tank holds `(j - i) × min(heights[i], heights[j])`. Try every pair and keep the largest.

The picture below walks the first example, one left wall at a time. The grid beside the walls has a cell for every pair: row is the left wall, column the right one. Each step fills one row.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 walls make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow. We need a way to rule out many pairs without measuring them.

## Close in from the shorter end

Start with the widest tank, between the first and last wall. In the first example, the last wall is only 1 high.

Now pair that short wall with any wall closer in. The tank gets narrower. It gets no taller, because the short wall still caps the water. So none of those tanks can beat the one we just measured.

That wall is finished. The picture below shows the widest tank, then crosses out its shorter wall.

<figure data-figure="finished-wall"></figure>

So measure the tank between the two ends, then step past the shorter one. Repeat until the ends meet, keeping the best amount. Moving two ends toward each other like this is called two pointers.

The picture below runs this on the first example. Each step draws the water between the two ends, up to the shorter wall, and works out how much it holds. Then it crosses out the shorter wall. In the grid of pairs, the measured pair turns blue and every pair the dropped wall was still in is crossed out with it. Brute force filled all fifteen cells; here five measurements rule out the rest.

<figure data-figure="close-in"></figure>

The amounts measured are 5, 12, 21, 4 and 5. The best, 21, appears between the walls of height 7 and 8. The last two tanks are narrow, so they can't improve it.

### Why nothing is missed

Each step drops one wall, and only after measuring its best possible tank among the walls left. So the best pair can't vanish unmeasured. When both ends are equal, dropping either one is safe, for the same reason.

The direction matters. Stepping past the taller wall keeps the short one, which still caps the water. On `heights = [1, 5, 5, 2]` that mistake returns 3, but the answer is 5.

### Cost

There are `n - 1` tanks to measure, one for each wall dropped. Each takes constant work, so this is O(n) time. Only the two positions and the best amount are stored, so it is O(1) space.
