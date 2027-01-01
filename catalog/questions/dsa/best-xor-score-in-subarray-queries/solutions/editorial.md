## Apply the rounds to every subarray

The score of one list is easy to find: run the rounds. The hard part is that a query asks about every subarray in its range, and there are many.

The whole range isn't always the best one. `[6, 3, 5, 9]` scores 9, but the piece `[5, 9]` inside it scores 12.

So do the literal thing first. For each query, take every subarray in the range, run the rounds on it, and keep the highest score. The picture below does this for the first example. Watch for the orange cells.

<figure data-figure="every-piece"></figure>

This is correct, because no subarray is skipped. But a range of `n` numbers has about n²/2 subarrays, and the rounds on one can take about n²/2 XORs. In total that grows like n⁴. With `q` queries the time is O(q × n⁴), far too slow for 2,000 numbers and 100,000 queries. The space is O(n).

Two things are wasted. Each query scores pieces that an earlier query already scored. And the rounds on a long piece repeat the rounds on the shorter pieces inside it.

## Score rows by left end, one pass from the right

Look again at the rounds on the whole list. We keep only the last number, but the others mean something too. The picture below shows what.

<figure data-figure="rounds"></figure>

Every number on the way is the score of the piece it came from. Just before the last round, two numbers are left. One is the score of the list without its last number. The other is the score without its first. So:

`score of lo to hi = score of lo to hi − 1, XOR, score of lo + 1 to hi`

One XOR gives each score, if both shorter ranges are scored first. So start at the last position and work back. Each row of the grid below needs only its own earlier cells and the row under it.

<figure data-figure="scores"></figure>

### The best inside a range

A query doesn't want the score of its range. It wants the best score anywhere inside. A subarray inside `lo` to `hi` does one of two things:

- It starts at `lo`. Its score is in row `lo`, and a running maximum along that row covers these.
- It starts later. Then it lies inside `lo + 1` to `hi`, and the row below already holds the best of those.

Keep the larger of the two. The second picture fills these bests beside the scores.

<figure data-figure="bests"></figure>

Every subarray falls in one of the two cases, so none is missed. Dropping the second case is the usual slip. On the first example, query 0 to 3 would then return 9 instead of 12.

Storing the best of each range this way is called interval dynamic programming: each range is built from ranges one number shorter.

### Two rows are enough

The pictures show whole grids, but a row reads only the row just below it. So the code keeps two rows of scores and two rows of bests.

That means a query must be answered while its row is there. So the queries are grouped by `lo` first. When row `lo` is finished, each of its queries reads `best[hi]`. The answer goes into the query's own place, so the order of the output is right.

### Cost

There are about n²/2 ranges. Each takes one XOR and two comparisons, and each query is one read. The time is O(n² + q). The rows take O(n) space, and grouping the queries takes O(q).
