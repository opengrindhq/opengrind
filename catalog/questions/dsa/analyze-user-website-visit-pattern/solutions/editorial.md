## Collect each user's patterns, then count users

Group the pages by user. Each user's pages are already in time order, because the timestamps increase.

For one user, list every way to pick three of their visits in order. Put those patterns in a set, so a pattern the user matches several times still counts once. Then add one to a total for each pattern in that set. Doing this for every user gives the number of distinct users behind each pattern.

Finally take the largest total. If several patterns share it, keep the smallest in dictionary order, comparing the first pages, then the second, then the third.

Take the second example, `username = [kim, kim, kim, kim]` with pages `x, y, x, y`. Kim matches four different patterns: `x y x`, `x y y`, `x x y` and `y x y`. Each has one user. The smallest is `x x y`.

With at most 50 visits, each user has at most C(50, 3) patterns, so the work is small. Time is O(n^3) in the worst case for one user, and the space is the same order.
