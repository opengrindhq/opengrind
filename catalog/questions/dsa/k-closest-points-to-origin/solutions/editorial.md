## Count the closer points

Give every point a rank: how many points are nearer to the origin than it is. Two points at the same distance are ordered by their position in the list, so every point gets a unique rank. The k nearest points are exactly the ones with rank below k.

Counting the ranks means comparing every pair of points. That is correct, but with 10,000 points it is about 100 million comparisons: O(n²) time, O(1) extra space.

## Sort all the points

Sort by squared distance and take the first k. This is O(n log n) time and O(n) space. It is fast enough at this size, but it puts all n points in order when only k of them are needed.

## Keep the k nearest in a heap

Walk through the points once, and keep a max-heap of at most k points, keyed by squared distance. The top of the heap is the farthest point kept so far. Push each new point; if the heap now holds k + 1 points, pop the top. The point that leaves is always the farthest, so the heap ends up with the k nearest.

Take the first example, `points = [[4, 4], [1, -1], [0, 3]]` with `k = 2`. The squared distances are 32, 2 and 9.

| Point | Squared distance | Heap after the step (largest on top) |
|---|---|---|
| (4, 4) | 32 | 32 |
| (1, -1) | 2 | 32, 2 |
| (0, 3) | 9 | 32, 9 and 2 are now three points, so 32 leaves: 9, 2 |

The heap holds (0, 3) and (1, -1), which is the answer in any order.

Each point is pushed once and popped at most once, and each heap operation costs O(log k). The total is O(n log k) time, and the heap never holds more than k + 1 points, so the space is O(k).
