## Walk again for each query

One query on its own is easy. The hard part is ten thousand of them on the same grid.

For one query, walk from the top-left cell to every cell below the query that you can reach. A breadth-first search does this: it keeps a queue of cells to visit, and marks each cell as seen so it is counted once. The number of cells collected is the answer.

The picture below does this for each query of the first example. Watch the orange cells.

<figure data-figure="walk-again"></figure>

Every walk is correct, but each one collects the last one's cells again. With 10,000 queries on 100,000 cells, that is up to a billion cell visits. For `k` queries it takes O(k · m · n) time and O(m · n) space.

## Grow one walk

Compare two queries. Any cell a walk can stand on for the lower query, it can also stand on for the higher one. **So as the query rises, the walk only gains cells.** Answer the queries from lowest to highest, and we never start over.

Now we need to know which cells to add. Call the cells beside the walk that aren't collected yet its **edge**. For each query, do this:

- Collect the lowest edge cell, as long as it is below the query. The cells beside it that we haven't seen join the edge.
- Stop when the lowest edge cell is the query or more. The number collected so far is the answer.

The picture below runs this on the same grid. Watch the 5: it stops the walk for query 5, then starts it off for query 10.

<figure data-figure="grow-one-walk"></figure>

To find the lowest edge cell quickly, keep the edge in a min-heap, which always has its smallest item in front.

### Why it's correct

Every cell we collect is below the current query and beside the walk, so the walk can reach it. None is missed either. When we stop, any way out of the walk must cross the edge. Every edge cell is at least as high as the lowest one, and that one is not below the query. So there is no way out.

### Near misses

- **Counting every low cell** returns 5 on `sealed-corner`, but the answer is 1. A ring of 9s cuts the start off from every other 2.
- **Standing on a cell equal to the query** returns 4 on `equal-walls`, but the answer is 1. The rule is strictly below.
- **Returning the answers lowest query first** gives `[0, 4]` on `example-3`, but the answer is `[4, 0]`. Sort the positions of the queries, not just their values, and write each answer at its own position.
- **Walking only right and down** returns 4 on `hook-up`, but the answer is 5. The picture below shows why.

<figure data-figure="right-and-down"></figure>

### Cost

Each cell joins the edge once and is collected at most once, however many queries there are. Each heap operation takes O(log(m · n)) time. Sorting the queries adds O(k · log k). The total is O(m · n · log(m · n) + k · log k) time. The edge and the seen marks take O(m · n) space, and the sorted positions and answers take O(k).
