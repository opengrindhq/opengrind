A road network has `n` towns, numbered 1 to `n`. Each road `[a, b, w]` joins towns `a` and `b` in both directions and takes `w` hours to drive.

Find the quickest route from town 1 to town `n`. If no route exists, return `[-1]`.

Otherwise return a list. Its first value is the total number of hours. The values after it are the towns on the route, in order, starting at 1 and ending at `n`. If several routes take the same quickest time, any one of them is fine.

Two towns can be joined by more than one road.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^4`
- `0 <= edges.length <= 2 * 10^4`
- Each road is `[a, b, w]` with `1 <= a, b <= n`
- `1 <= w <= 10^5`
