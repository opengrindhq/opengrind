You are given `points`, a list of distinct points `[x, y]` on a plane. Alice and Bob each take one of these points, and every other point is left for other people, one per point.

Alice wants to be alone with Bob. She draws a rectangle fence whose upper-left corner is her point A and whose lower-right corner is Bob's point B. The fence is the closed rectangle, so its edges count. It can be flat, a line or a segment, when A and B share an `x` or a `y` value.

Alice is sad if any other point lies inside the fence or on its edges. A pair is only valid if A is upper-left of B, meaning A's `x` is at most B's `x` and A's `y` is at least B's `y`, and A and B are different points.

Return the number of valid pairs (A, B) that leave Alice happy.

## Constraints

- `2 <= points.length <= 1000`
- `points[i].length == 2`
- `-10^9 <= points[i][0], points[i][1] <= 10^9`
- All `points[i]` are distinct.
