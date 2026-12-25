## Count the unit cells

One rectangle's area is width × height. Two rectangles together are harder, because the shape they cover may have no width or height of its own.

All the corners are integers, so we can cut the plane into unit squares. Take the box around both rectangles and look at every square in it. A square counts if either rectangle covers it.

The picture below counts the first example, one column at a time. Watch the green squares. Both rectangles cover them, but each still counts once.

<figure data-figure="unit-squares"></figure>

This is correct, because each square is looked at once. It is also slow. The box can be 20,000 wide and 20,000 high, which is 400 million squares. For a box `W` wide and `H` high, it takes O(W × H) time and O(1) space.

## Add the areas and remove the shared part

Multiplying counts a whole rectangle in one step, so let's use that. Add the two areas. The only thing wrong with that sum is the part both rectangles cover, which was added twice. Take it off once and the sum is right.

That works because the shared part is a rectangle too. Look across first. A point is in both only after the later one has started and before the earlier one ends. So the shared part runs from the larger left edge to the smaller right edge. Going up, it runs from the larger bottom edge to the smaller top edge.

The picture below builds the sum on the first example. Watch the two green bars, and the block where they meet.

<figure data-figure="shared-part"></figure>

Adding two groups and taking off what is in both is called inclusion-exclusion.

### When there is a gap

If the rectangles are apart, there is no shared part, but the code still computes a width and a height. The picture below leaves them as they come out, on the second example.

<figure data-figure="empty-block"></figure>

A negative side means the end comes before the start: a gap. No length is shared in that direction, so the side should be zero. That is what `max(0, …)` does.

Both sides need it. In the next picture the rectangles line up across, so the width is positive. Only the height shows the gap. Watch what the finished code does with it.

<figure data-figure="one-gap"></figure>

Without the zero, the height would be -3 and the shared area -3. Taking away a negative adds it, so the code would return 11, not 8. The test `vertical-gap-trap` catches this.

### Why it is right

If both sides are positive, every point in the green block is in both rectangles, and no other part has area in both. If either side is zero or less, they share no area, and the code takes off zero. That covers touching edges and a rectangle with no width. When one rectangle is inside the other, the shared part is the whole inner one.

### Cost

There are a few comparisons, sums and products, whatever the coordinates are. That is O(1) time and O(1) space. The two areas add up to at most 800 million, which fits in a 32-bit integer.
