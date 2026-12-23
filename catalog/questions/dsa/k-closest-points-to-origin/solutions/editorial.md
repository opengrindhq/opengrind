## Count the points closer to each one

We need the `k` nearest points, but the list comes in no order. Looking at one point doesn't tell us whether it is among them.

First, a measure. A point's straight-line distance from the origin is √(x² + y²). A smaller square always has a smaller root, so we compare `x² + y²` and skip the root.

The simplest way is to ask, for each point, how many others are nearer. If the count is below `k`, the point belongs in the answer.

The picture below does this on the fourth example, where `k = 3`. Orange is the point being counted for.

<figure data-figure="count-nearer"></figure>

Ties need a rule. When two points are equally far, the one earlier in the list counts as nearer. Then exactly `k` points have a count below `k`.

Every point is compared with every point. For 10,000 points that is 100 million comparisons: O(n²) time. Beside the answer it stores only a few numbers, so it takes O(1) space.

## Sort all points by distance

One sort answers the same question for every point at once. Sort by squared distance and take the first `k`.

In the fourth example the order is 4, 5, 10, 13, 16, 25. The first three belong to (-2, 0), (1, 2) and (-3, -1).

The sort takes O(n log n) time, and the sorted copy takes O(n) space. But it also puts 13, 16 and 25 in order, and nobody asked about those.

## Keep the k nearest in a max-heap

Suppose we already hold `k` points and a new one arrives. That is one too many, so one must go. Drop the farthest: `k` other points are at least as near, so the answer never needs it.

So we need the farthest kept point, again and again. A max-heap fits, because it always has its largest item on top. Here the item is a point, ranked by its squared distance.

Go through the points once:

1. Push the new point.
2. If the heap now holds more than `k` points, pop the top.

In the picture below, orange is the new point. The blue band is as high as the farthest point kept. Watch it fall as nearer points arrive.

<figure data-figure="farthest-leaves"></figure>

A new point above the band goes in and comes straight back out, as (4, 3) does.

### Why nothing is missed

A point leaves only when `k` points at least as near are still held. If one of those leaves later, a point at least as near takes its place. So the point that left is never needed again. After the last point, the heap holds the `k` nearest.

One trap is dropping the wrong point. Say we replace the last point kept, not the farthest. On `points = [[5, 0], [1, 0], [2, 0]]` with `k = 2`, the last one kept is (1, 0). The new point (2, 0) is no nearer than that, so it is skipped. That keeps (5, 0) and (1, 0). The right answer is (1, 0) and (2, 0).

Another is adding `|x| + |y|` in place of the squares. That measures a walk along a grid, not a straight line. On `points = [[3, 0], [2, 2]]` with `k = 1`, it gives 3 and 4, so it returns (3, 0). The squared distances are 9 and 8, and the answer is (2, 2).

### Cost

Each point is pushed once and popped at most once. The heap never holds more than `k + 1` points, so each push or pop takes O(log k). That is O(n log k) time and O(k) space.

When `k` is small, this is close to one plain pass. When `k` is close to `n`, sorting is just as good.
