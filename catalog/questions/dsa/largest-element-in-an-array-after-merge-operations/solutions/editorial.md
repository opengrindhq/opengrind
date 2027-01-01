## Build a group back from every element

The order of the moves matters. Take `[2, 2, 3]`. Merge the two 2s first and we get 4, which can't move into the 3. Merge the middle 2 into the 3 first and we get 5, then the other 2 joins to make 7. Trying every order takes far too long.

So look at the end result instead. A move only adds an element into its right neighbour. Whatever is left at the end is a group of neighbours, merged into its last element.

Fix that last element. Now the best order is clear: let the elements before it join one at a time, nearest first. Each one joins if it is at most the total so far. The total only grows, so joining never hurts the next one.

When an element is bigger than the total, the group stops. No other order would let it in. The elements to its right can't make more than that total, and merging anything into it only makes it bigger.

The picture below does this on the fourth example, for every last element in turn. Watch the rows of the grid: each one is a group built from nothing.

<figure data-figure="every-group"></figure>

This is correct, but it adds up the same elements again and again. When the values rise, every group runs back to the front. With 100,000 elements that is about 5 billion additions. The time is O(n²) and the space is O(1).

## Scan from the right with a running total

Look at the grid again. The group ending at position 5 took in positions 3 and 4. The groups ending at 3 and at 4 held only parts of it, so they could never win.

That is true every time: **an element that joined a group never needs its own try as the last one.** All values are positive, so a part of a group always totals less than the group.

So walk once from the end to the front, with the total of one group:

- If the element is at most the total, it joins, and the total grows.
- If it is bigger, the group is finished. Keep its total if it is the largest, and start a new group from this element.

The picture below walks the same example. In the lower row, a cross is a position we never try as a last element. Only three of the seven positions are tried.

<figure data-figure="one-scan"></figure>

After the walk, the group at the front still has to be compared with the best finished one. Here it is the answer, 23. On `[7, 2, 4]`, leaving it out returns 6 instead of 7.

### Why nothing is missed

Each position either ends one of our groups or sits inside one. If it ends a group, we built the best group for it. If it sits inside, its own group is a part of ours.

Compare with the total, not with the neighbour. In the picture, the 5 is bigger than the 1 beside it, but the group has already grown to 5, so the 5 joins. On `[4, 3, 2, 2]`, comparing with the neighbour returns 4, but the answer is 11.

An equal element joins too. On `[5, 5, 3]`, refusing it returns 5 instead of 10.

This is a greedy algorithm: it takes every element it can, as soon as it can, and never undoes a choice.

### Cost

Each element is looked at once, so the time is O(n). We keep one total and the best so far, so the space is O(1). The total can reach 100,000 × 1,000,000 = 10^11, so it needs a 64-bit integer.
