## Count the unit cells

Cut the plane into unit squares. Look at every square in the box that holds both rectangles. A square counts if its corner lies inside either rectangle. The count is the covered area, since every square has area one.

This is exact, and it is simple to get right. But the box can be 20,000 wide and 20,000 high, which is 400 million squares. It is far too slow for the largest inputs, though fine for small ones.

## Add the areas and remove the shared part

Find the area of each rectangle, add them, and subtract the area they share. A shared part counted twice must be taken away once.

The shared part is a rectangle too. Its left edge is the larger of the two left edges. Its right edge is the smaller of the two right edges. Its bottom and top edges work the same way. Its width is the right edge minus the left edge, and its height is the top minus the bottom.

When the rectangles do not meet, one of those differences is negative. Clip it at zero, and the shared area becomes zero.

On the first example, `(1, 1)` to `(4, 5)` and `(2, 3)` to `(6, 8)`: the first area is 3 × 4 = 12 and the second is 4 × 5 = 20. The shared width is min(4, 6) − max(1, 2) = 2, and the shared height is min(5, 8) − max(1, 3) = 2. So the shared area is 4, and the answer is 12 + 20 − 4 = 28.

This takes constant time and constant space.
