## Try every pair of counts

A split has to use up every candy and keep all three children within the limit. Three counts look like three loops, but the last child gets whatever is left.

So pick a number for the first child, then one for the second. The third is `n - first - second`. Count the split if all three numbers are at most `limit`.

The picture below runs this on the fourth example, 8 candies with a limit of 3. Each cell of the triangle is one split. Watch how few cells turn green.

<figure data-figure="every-split"></figure>

It is correct, because each cell is a different split and none is skipped. But a million candies make about 500 billion cells. That is O(n²) time and O(1) space, which is far too slow.

## Count all splits, then remove the overs

Look at where the red cells lie. They fill the three corners of the triangle, one corner for each child who is over the limit. If we can count a triangle without visiting it, we can count the corners the same way.

**The whole triangle.** Forget the limit. The rows hold `n + 1` cells, then `n`, and so on down to 1. The sum is `(n + 2) × (n + 1) / 2`. This count of free splits is known as stars and bars.

**One corner.** A child is over the limit from `over = limit + 1` candies up. Hand the first child that many before sharing anything. The first child is now over, whatever happens to the rest. The other `n - over` candies are shared freely, so the same formula counts them. The picture below shows it.

<figure data-figure="one-corner"></figure>

The other two corners have the same size, because the children are interchangeable. So count everything and take away three corners.

That takes away too much. A split with two children over lies in two corners, so it is taken away twice. We add it back once for that pair of children. The picture below makes these corrections one at a time. Watch the red cells.

<figure data-figure="four-counts"></figure>

This method of taking away and adding back is called inclusion-exclusion.

### Why every split ends up right

The last step also takes away the splits with all three children over. In the run above there were none. With 6 candies and a limit of 1 there is one: 2, 2 and 2. The picture below follows one split of each kind through the four counts.

<figure data-figure="every-kind"></figure>

A split that fits is counted once. Every other split ends at zero. That holds for any `n` and `limit`.

Stopping after the three corners is the common mistake. With 6 candies and a limit of 2 it returns -2, and the answer is 1. The test `trap-two-over` catches it.

The formula needs a guard too. When `left` is negative, no split exists, so `ways` must be 0. Without the guard, the formula invents splits for a negative number of candies.

### Cost

There are always four counts, each a few multiplications. That is O(1) time and O(1) space, for any input. With a million candies there are about 500 billion splits, so keep the count in a 64-bit integer.
