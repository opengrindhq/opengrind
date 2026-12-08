## Count the points on the line through every pair

Any line that holds two or more points is the line through some pair of them. So try every pair, and for each pair count the points on the line through it. A point lies on the line when the cross product of the pair's step and the point's step from the first point is zero. This is correct and simple, but each pair costs a full pass over the points: O(n^3) time for n points, O(1) space. With 300 points that is about 13 million checks in the worst case, so it is a fair first answer and a poor habit to keep.

## From each anchor, count the reduced steps

Take a point as the anchor. Each other point lies in some direction from it, and every point on a line through the anchor lies in the same direction. So the anchor's question is: which direction has the most points?

Write each direction as a step `(dx, dy)`, with the sign fixed so that `dx` is positive, or `dx` is zero and `dy` is positive. Divide both parts by their greatest common divisor, so `(2, 4)` and `(1, 2)` become the same key `(1, 2)`. Count the keys in a hash map. The biggest count is the number of other points on the best line through the anchor, so add one for the anchor. Take the best over all anchors. O(n^2) steps, each with a small gcd: O(n^2 log M) time, O(n) space.

On the first example, `[[0, 0], [1, 1], [2, 2], [3, 5]]`, take the anchor `(0, 0)`. The steps are `(1, 1)`, `(2, 2)` and `(3, 5)`. Reduced, they are `(1, 1)`, `(1, 1)` and `(3, 5)`. The key `(1, 1)` has two points, so the best line through the anchor holds three.
