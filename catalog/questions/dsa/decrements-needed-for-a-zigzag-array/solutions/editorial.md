## Make the moves one by one

Every move changes how one element compares with both of its neighbours, so a fix in one place can seem to break another. It helps to settle first which elements should end up low.

There are only two patterns. Either the elements at even indexes are low and the odd ones are peaks, or the other way round. We can price both and keep the smaller count.

Now take one pattern. Suppose a low element isn't below the peak beside it. Lowering the peak makes that worse, so only the low element is worth lowering. Take 1 off it until it is below its neighbours, and count the moves.

The picture below draws the fourth example as piles of squares, once for each pattern. Each step takes one square off a green pile.

<figure data-figure="one-square"></figure>

The pattern with even piles low takes 4 moves. The one with odd piles low takes 3, so the answer is 3.

Each pattern needs a fresh copy of the array. If the second pattern starts from piles the first one already lowered, it counts moves that nobody needs. On this same example, that mistake returns 4.

With `n` elements of size up to `V`, a pattern can take about `n × V / 2` moves. So the time is O(n × V), and the copy takes O(n) space. It passes here, where both are at most 1,000. With values in the billions it would be far too slow.

## Lower the low positions for each pattern

We made the moves one at a time, but we knew where each pile would stop. Its neighbours are peaks, and peaks never move.

The picture below shows why. It looks at the middle pile, between peaks of 3 and 4.

<figure data-figure="peaks-stay"></figure>

To be below both peaks, the pile must be below the smaller one. The highest it can stay is `smaller - 1`. If it is taller than that, it loses `nums[i] - (smaller - 1)`. If it is already that low, it loses nothing.

So each low pile costs one subtraction. The picture below runs both patterns again. Watch each green pile lose all its squares in one step.

<figure data-figure="one-subtraction"></figure>

The totals are 4 and 3 again, but five steps replace seven moves. The array is never changed, so no copy is needed.

### Why this is the fewest

In a fixed pattern, each low element must lose at least its own drop, even if no peak moves. Two low elements are never next to each other, so their drops don't affect one another. Making exactly those drops gives a valid zigzag, so the sum is the fewest moves for that pattern. Every zigzag follows one of the two patterns, so the smaller sum is the answer.

Three mistakes come close:

- **Trying one pattern only.** `[5, 1, 5, 1, 5]` is already zigzag and needs 0 moves. With only the even piles low, we would count 15.
- **Stopping level with the neighbour.** The comparison is strict. On `[3, 3, 3]` this returns 0, but the answer is 1.
- **Adding a negative drop.** In `[4, 6, 5]` the 4 is already lower than it needs to be. Without the check for zero, this returns −1 instead of 0.

### Cost

Each pattern looks at half the elements, and each one takes constant work. That is O(n) time for both. We keep only a few numbers, so the space is O(1).
