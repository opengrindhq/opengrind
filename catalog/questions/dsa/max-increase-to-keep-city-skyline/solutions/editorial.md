## Scan the row and column for each building

A building can hide behind a taller one, so it can often grow without being seen. The hard part is knowing how far, because it is seen from two directions.

Take one building. From the east or west, its row looks as high as the tallest building in that row. From the north or south, its column looks as high as the tallest building in that column. The picture below asks both questions of one building in the first example.

<figure data-figure="two-limits"></figure>

So a building may rise to the lower of two heights: its row's tallest and its column's tallest. Stopping lower wastes height. Going higher sticks out in one of the views.

The simplest program follows that rule word for word. For each building, read its whole row and its whole column, take the lower of the two tallest heights, and add the growth. Watch the blue cells: that is how much each building reads.

<figure data-figure="scan"></figure>

This is correct. But row 0 is read three times, once for each building in it, and its tallest height is 3 every time. An `n` by `n` city has n² buildings, and each one reads about 2n heights. That is O(n³) time. Only a few numbers are kept, so the extra space is O(1).

With `n` at most 50, this is about 250,000 heights, so it still runs quickly. The next approach does less work for the same answer.

## Find each row's and column's tallest, then cap each building

Every building in a row shares the same row tallest, and every building in a column shares the same column tallest. So those heights need finding only once.

First read the grid and keep the tallest height of each row and of each column. Then visit each building again. Its limit is the lower of two kept numbers, however large the city is.

In the picture below, the kept heights stand at the edges of the grid. Watch how each building reads two of them, and no other building.

<figure data-figure="cap"></figure>

### Why it is correct

No building can pass its limit, because it would then rise above every building in its row or its column, and that outline would change.

All the buildings can also reach their limits together. None of them passes its row's or column's tallest, so no outline goes up. The tallest buildings are still there, so no outline goes down. Every building gets the most it can, and so the total is the largest possible.

### The near misses

- **Using only the row's tallest.** On `rows-only-trap`, the grid is `[[3, 0], [0, 1]]`. The top right building would rise to 3, but column 1 is only 1 high. This returns 4, and the answer is 2.
- **Using the tallest building in the city.** On `global-cap-trap`, the grid is `[[9, 0], [0, 1]]`. Every building would rise to 9, which returns 26. The answer is 2.

### Cost

Finding the tallest heights reads each building a fixed number of times, and so does adding the growth. That is O(n²) time. There is one kept height for each row and each column, so the extra space is O(n).
