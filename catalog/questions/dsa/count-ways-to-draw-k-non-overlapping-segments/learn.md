## Pattern

Counting arrangements of intervals on a line, where neighbours may touch but may not overlap.

## Key insight

Sort the segments from left to right. A touch is a shared point. If each later segment is moved right by one more than the one before it, every touch becomes a strict step and every overlap becomes a repeat. The moved numbers form one plain list with no repeats, and that list fits into a fixed number of slots. So counting the sets means counting how many such lists exist.

## Questions that lead there

1. For k equals 1, how many segments can you draw on n points? Count them for four points.
2. For k equals 2 on three points, which pairs of segments are legal? Why is the pair 0 to 2 and 1 to 2 not legal?
3. On five points, two segments may meet at the middle point. Does that make them overlap? What if one of them runs past that point?
4. List the ends of all the segments from left to right. What can you say about each pair of neighbouring ends, if they are allowed to touch?
5. Suppose the i-th segment, counting from the left, is moved right by i minus 1. What happens to a touch between two neighbours?
6. So what kind of list do the moved numbers form, and how many positions can they fill?

## Traps

- **Forbidding touches.** The candidate counts sets of 2k different points. Ask: on five points, can a segment from 0 to 2 and one from 2 to 4 both be drawn? Let them run `touching-pair`.
- **Off by k minus one.** The candidate shifts the ends but counts the wrong number of slots, one too many or one too few. Ask: when segments are stacked, how far can the moved numbers reach? Let them run `three-in-a-row`.
- **Forgetting the modulo.** The candidate returns the raw count. Ask: how large is the count for a thousand points and two segments? Let them run `thousand-pair`.

## Prerequisites

- Combinations: counting the ways to pick items from a set, and Pascal's rule.
- Modular arithmetic, including why a count can be reduced at the end.
- Turning an ordering condition into a list with no repeats.
