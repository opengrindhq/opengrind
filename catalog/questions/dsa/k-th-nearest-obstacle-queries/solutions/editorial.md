## Sort after every query

The answer can change with every new obstacle, and they come in no order. One distance alone doesn't tell us its place among the others.

The simplest way is to keep every distance. After each query, sort them all, nearest first, and read place `k`. Positions start at 0, so that is position `k - 1`. While there are fewer than `k` distances, the answer is -1.

The picture below runs this on the first example, where `k = 3`. Watch the last step: 8 arrives, and the whole row is sorted again.

<figure data-figure="sort-again"></figure>

It is correct, since place `k` in sorted order is what the question asks for. Two obstacles at the same distance sit in the row twice, so each takes a place.

The cost is the trouble. With `q` queries, each one sorts up to `q` distances, so the time is O(q² log q). With 200,000 queries, about 20 billion distances go through the sorts in all. The space is O(q).

## Keep the k nearest in a max-heap

Obstacles are never removed. So once `k` others are nearer than an obstacle, it can never be in place `k` again. We can forget it for good.

That leaves only the `k` nearest to keep. The farthest of those is in place `k`, so it is the answer.

On every query we need the farthest one kept, and sometimes it must leave. A max-heap fits, because it always has its largest item on top. For each query:

1. Push the new distance.
2. If more than `k` are kept, pop the top.
3. If exactly `k` are kept, the top is the answer. Otherwise it is -1.

In the picture below, the blue band is as high as the farthest one kept. An obstacle above it goes in and comes straight back out, as (4, -4) does.

<figure data-figure="keep-k"></figure>

A nearer obstacle stays, and the farthest leaves in its place. The next picture shows this with `k = 2`. Watch the band: it can fall, but it never rises.

<figure data-figure="farthest-leaves"></figure>

### Why nothing is missed

An obstacle leaves only when the `k` still kept are at least as near. If one of those leaves later, one at least as near takes its place. So an obstacle that left is never needed again. In a tie, either one may leave, because the distance left on top is the same.

### Two traps

The first is keeping the wrong end. For the k-th largest value in a stream, a min-heap is right: the smallest leaves. Copy that here and the nearest obstacle leaves. The picture below runs it on the same three obstacles. After the second query it answers 2, but the second nearest is 5 away.

<figure data-figure="wrong-end"></figure>

The second is adding `x + y` without the absolute values. On `queries = [[3, 0], [0, -2], [1, 1], [4, -4]]` with `k = 3`, (0, -2) then counts as -2, and (4, -4) as 0. The last answer comes out as 2, not 3.

### Cost

Each distance is pushed once and popped at most once. The heap holds at most `k + 1` distances, so each push or pop takes O(log k). That is O(q log k) time in all. The space is O(k), besides the answers.

The largest distance is 10⁹ + 10⁹ = 2,000,000,000. That still fits in a signed 32-bit integer.
