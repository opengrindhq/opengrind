You are given `points`, a list of `n` points on a plane, where `points[i] = [x, y]`. You are also given a string `s` of length `n`. The character `s[i]` is the tag of point `i`, and it is a lowercase English letter. All points have different coordinates.

Picture a square centred at the origin `(0, 0)` whose sides are parallel to the axes. Its side can have any length of zero or more. A point counts as inside the square when it lies on the boundary or within it.

A square is valid when no two of the points inside it have the same tag.

Return the largest number of points that a valid square can contain.

## Constraints

- `1 <= n == points.length == s.length <= 10^5`
- `points[i].length == 2`
- `-10^9 <= points[i][0], points[i][1] <= 10^9`
- `s` consists only of lowercase English letters.
