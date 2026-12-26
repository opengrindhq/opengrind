You are given a list of rectangles that do not overlap. Each one is written `[a, b, x, y]`: `(a, b)` is its bottom-left corner and `(x, y)` is its top-right corner. A rectangle covers every integer point inside it and on its edges, both corners included. No point is covered twice.

Implement the class `Solution`:

- `Solution(rects)` stores the given rectangles.
- `pick()` returns a random integer point `[u, v]` covered by one of the rectangles. Every covered point must be equally likely, on every call, whatever earlier calls returned.

The picture shows the rectangles and calls of the second example.

<figure data-figure="question"></figure>

The answers are random, so yours may differ from the ones shown. The judge checks that every answer is a covered point. Over many calls, it also checks that each rectangle comes up about as often as its number of points says.

## Constraints

- `1 <= rects.length <= 100`
- `rects[i].length == 4`
- `-10^9 <= a <= x <= 10^9`
- `-10^9 <= b <= y <= 10^9`
- `x - a <= 2000`
- `y - b <= 2000`
- The rectangles do not overlap, and they come in any order.
- At most `10^4` calls are made to `pick`.
