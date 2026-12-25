## Measure every cell against every thief

A route is only as safe as its closest call. You can't tell how close a cell comes to a thief until you know where its nearest thief is.

So there are two jobs. First, find every cell's distance to its nearest thief. Then find the route whose smallest distance is as large as possible.

The plain way to do the first job is to measure. For each cell, work out the distance to every thief and keep the smallest. The picture below does this for one cell of the fourth example.

<figure data-figure="measure"></figure>

This is correct, but slow. A 400 by 400 grid has 160,000 cells, and any number of them can be thieves. If every cell holds one, that is more than 25 billion measurements.

The second job is the same in both approaches, so we explain it below. With `k` thieves, the total is O(k·n² + n² log n) time. The distances and scores take O(n²) space.

## Spread from all thieves, then take the best score first

### Every distance in one search

Measuring every cell afresh wastes work. Two neighbouring cells' distances differ by at most 1. So turn it round and let the thieves do the reaching.

Put every thief in one queue, at distance 0. Take cells off the front. Each neighbour not reached yet gets one more than the cell taken, and joins the back.

The picture below runs this on a small grid with a thief in two corners. Watch the searches meet in the middle. No number ever changes.

<figure data-figure="spread"></figure>

The queue hands out all the 1s, then all the 2s, and so on. So the first number a cell gets comes from its nearest thief, and it never needs changing. This is a breadth-first search with many starts, or multi-source BFS.

### The best route

Give each route a score so far: the smallest distance on it. One more step can lower the score or leave it alone. It can never raise it.

So always go on from the reached cell with the highest score. No other way to that cell can do better. It would have to pass another waiting cell, whose score is no higher.

A new neighbour's score is the smaller of two numbers: the score of the cell we took, and the neighbour's own distance. The picture below carries on with the same grid. Among the scores, watch the two 0s wait while the 1s go on.

<figure data-figure="best-first"></figure>

When the finish is taken, its score is the answer. The middle cell is 2 from a thief, yet it scores only 1. Every route there had already come within 1.

This is Dijkstra's algorithm with the smallest distance on a route in place of a total. A max-heap finds the highest waiting score.

### Traps

The start and the finish count. If either holds a thief, the answer is 0. The code checks both first.

The best route may have to go up or left. Filling in scores with moves right and down only looks simpler, but on `needs-backtrack` it returns 0. The answer is 1, as the picture below shows.

<figure data-figure="detour"></figure>

### Cost

The first search takes each cell once, so it is O(n²) time. In the second, a cell's first score is its best, because scores are taken from high to low. So each cell joins the heap once at most, and each join or take costs O(log n). The total is O(n² log n) time and O(n²) space.

### Another way to find the route

The JavaScript code does the first job the same way and the second one differently. It picks a score and asks whether some route stays at least that far from every thief. A plain search over the cells that are far enough answers that.

If one score works, every lower score works too. So it halves the range of scores each time, which is binary search on the answer. There are about 2n scores to choose from, so this is also O(n² log n) time and O(n²) space.
