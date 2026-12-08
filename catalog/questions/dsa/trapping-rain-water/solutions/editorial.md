## Scan both ways from every column

For each column, scan left for the tallest at or before it and right for the tallest at or after it. The water above it rises to the lower of the two; add that level minus the column's height. O(n²) time, O(1) space.

## Tallest-so-far arrays from both ends

Build one array of the tallest height from the left up to each position, and one from the right, each in a single pass. Then each column's water is `min(left[i], right[i]) - height[i]`. O(n) time, O(n) space.

## Fill layer by layer with a stack

Keep a stack of indices whose heights don't increase. When a taller column arrives, pop the top: it's the floor of a pool walled by the new stack top on the left and the arriving column on the right. Add width × (lower wall − floor). O(n) time, O(n) space.

## Two pointers moving inward

Start a pointer at each end and keep the tallest height seen from each side. Always move the side whose column is shorter: its water level is its own side's maximum, because the other side already has a column at least that tall.

On the first example, `height = [4, 1, 3, 0, 1, 5, 2, 2, 3]`:

| Left | Right | Move | Side max | Water added | Total |
|---|---|---|---|---|---|
| 0 (height 4) | 8 (height 3) | right | 3 | +0 | 0 |
| 0 (height 4) | 7 (height 2) | right | 3 | +1 | 1 |
| 0 (height 4) | 6 (height 2) | right | 3 | +1 | 2 |
| 0 (height 4) | 5 (height 5) | left | 4 | +0 | 2 |
| 1 (height 1) | 5 (height 5) | left | 4 | +3 | 5 |
| 2 (height 3) | 5 (height 5) | left | 4 | +1 | 6 |
| 3 (height 0) | 5 (height 5) | left | 4 | +4 | 10 |
| 4 (height 1) | 5 (height 5) | left | 4 | +3 | 13 |

O(n) time, O(1) space.
