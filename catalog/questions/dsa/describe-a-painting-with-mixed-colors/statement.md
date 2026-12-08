Picture a long, thin painting laid out along a number line. Several segments were painted over it, and each segment has its own color. The entry `segments[i] = [start, end, color]` paints the half-open range from `start` up to, but not including, `end`. No two segments share a color.

Where segments overlap, their colors mix into one mixed color: the set of every color that covers that spot. To keep the answer short, a mixed color is reported only as the sum of its colors.

Describe the finished painting with as few pieces as possible. Each piece is a half-open range `[left, right)` in which the set of mixed colors stays exactly the same from one end to the other. Two neighbouring stretches with the same sum still count as two pieces if their sets of colors differ. Leave out any stretch that no segment covers.

Return the pieces as `[left, right, sum]` lists, in any order.

## Constraints

- `1 <= segments.length <= 2 * 10^4`
- `segments[i].length == 3`
- `1 <= start < end <= 10^5` for each segment
- `1 <= color <= 10^9`
- Every color is different from the others.
