A long, thin painting lies along a number line. It was painted in segments, each with its own color. The entry `segments[i] = [start, end, color]` paints the half-open range `[start, end)`: from `start` up to, but not including, `end`. Colors are positive integers, and no two segments share one.

Where segments overlap, their colors mix. The mixed color of a spot is the set of all colors that cover it. In the answer, a mixed color is written only as the sum of its colors.

<figure data-figure="question"></figure>

Describe the finished painting with as few pieces as possible:

- A piece is a half-open range `[left, right)` with the same set of colors all the way along.
- Two stretches that touch and have the same sum are still two pieces if their sets of colors differ.
- A stretch that no segment covers is left out.

Return the pieces as `[left, right, sum]` lists, in any order.

## Constraints

- `1 <= segments.length <= 2 * 10^4`
- `segments[i].length == 3`
- `1 <= start < end <= 10^5` for each segment
- `1 <= color <= 10^9`
- Every color is different from the others.
