## Try every score from the highest down

A route is only as good as its lowest cell, and you can't see that cell until the route is finished. The largest neighbour now may lead only to low cells later.

Trying every route is hopeless, because a grid can have far too many. So turn the question round. Pick a score first, then ask: can we reach the bottom-right corner using only cells of that score or more? That is a yes or no question.

It is easy to answer. Start at the top-left cell, if it is high enough itself. Reach every neighbour that is high enough, then look round each of those cells in turn. If the corner is reached, the score works.

The picture below asks this about the first example, `[[5, 9, 1], [6, 8, 2], [7, 4, 9]]`, for two scores. Watch the bottom-right corner. Its two neighbours are 2 and 4, so score 5 can use neither, but score 4 can get in through the 4.

<figure data-figure="one-score"></figure>

Which scores are worth asking about? A route's score is always the value of one of its cells. So list the distinct values, and try them from the highest down. The first score that works is the answer.

<figure data-figure="each-score"></figure>

### Cost

One search takes O(m·n) time, because it looks round each cell at most once. With V distinct values, the total is O(V·m·n). A grid of 100 by 100 can hold 10,000 different values, so that is up to 10,000 searches. The reached cells and the list of values take O(m·n) space.

## Binary search over the scores

The searches above repeat each other. Each one starts from nothing, and a failed search rules out only one score.

It could rule out many more. The picture below shows the first example at three scores. As the score goes down, cells open and none close.

<figure data-figure="lower-score"></figure>

So if a score works, every lower score works too. If a score fails, every higher score fails too. One search in the middle of the sorted values settles a whole side of them.

Keep two positions in the sorted values, `lo` and `hi`, with the answer always between them. At first they are the two ends. Then search with the score at `mid`, halfway between them.

- If the score works, move `lo` onto `mid`, which may be the answer.
- If it fails, move `hi` to `mid - 1`.

Stop when `lo` and `hi` meet. The picture below needs three tries on the first example. Going down the list took six.

<figure data-figure="halve-scores"></figure>

Halving a list of possible answers like this is called binary search on the answer. The search from the top-left takes the cell that has waited longest first, from a queue. That makes it a breadth-first search. Any order would reach the same cells.

### Why nothing is missed

A score is crossed out because it fails, or because a higher one works. The answer is the highest score that works, so it is never crossed out.

The lowest value in the grid always works, since no cell is below it. So there is always an answer to find.

### Traps

The best route may need to turn back up or left. In `needs-backtrack`, moving only right and down gives 0, but the answer is 1.

The top-left cell counts too. In `one-column`, the grid is a 3 above an 8. A search that never checks the 3 returns 8.

Round `mid` up. With two scores left, rounding down gives `mid = lo`. When that score works, `lo = mid` changes nothing and the loop never ends.

### Cost

There are at most m·n distinct values, and each search halves what is left. So 10,000 values need at most 14 searches. Each takes O(m·n) time, and so the total is O(m·n·log(m·n)), which also covers the sort. The values, the reached cells and the queue take O(m·n) space.
