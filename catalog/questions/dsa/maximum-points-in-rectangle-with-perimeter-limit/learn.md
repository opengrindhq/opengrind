## Pattern

Fix two of the four sides, then use a sliding window over the sorted heights for the other two.

## Key insight

Width and height share half of the perimeter. Once the left and right sides are chosen, the room for height is known. So the question becomes: how many sorted heights fit within that room?

## Questions that lead there

1. Show `question`. Which points decide where the four sides of a rectangle go?
2. Show `snug` up to the loose rectangle. Could a side move and still keep every point inside? Now show the last part.
3. So which x-values are worth trying for the left and right sides?
4. The perimeter is limited. What does that say about width plus height?
5. If you tried every pair for all four sides, how many rectangles is that for 100 points?
6. Suppose the rectangle has no width. How much height can it have? Show `one-line`, then step through it.
7. When a point is dropped from the bottom, could it ever come back? Why not?
8. Now the sides are apart. What does the width take away from the height? Show `sides`, then step through it.
9. When a pair is too wide, what about the sides further right?

## Traps

- **Forgetting to halve.** Ask: "What is the perimeter of a rectangle 6 wide and 0 tall?" Let them run `wide-row-trap`.
- **Starting at one point's corner.** Ask whether the left side and the bottom side must touch the same point. Let them run `falling-diagonal`.
- **Leaving out points on the edge.** Ask what happens when the gap equals the room exactly. Let them run `tall-thin`.
- **Heights not in order.** The slide only works when no later height is lower. Let them run `unsorted-scatter`.
- **Splitting the limit evenly.** Ask whether width and height must be equal. Let them run `cluster-in-middle`.

## Prerequisites

- Sorting a list of points by one coordinate.
- A window over a sorted list that grows at one end and shrinks at the other.
