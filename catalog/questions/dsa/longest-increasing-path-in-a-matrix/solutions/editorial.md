## Follow every path from every cell

The longest path can start anywhere and turn at any cell. Nothing on the grid shows where it begins.

So try every start. From a cell, walk to each larger neighbour and find the longest path from there. The best of those, plus one for the cell itself, is the longest path from this cell. If nothing beside it is larger, the answer is 1.

The picture below does this on the fourth example. Each step after the first adds the walk from one more start. Watch the orange box, the cell holding 5.

<figure data-figure="every-path"></figure>

This is correct, because no start and no step is skipped. Two shortcuts look tempting, and both miss paths:

- **Only moving right and down.** On `[[2, 3], [1, 4]]` the best path starts by going up. This shortcut returns 3, but the answer is 4.
- **Always climbing to the smallest larger neighbour.** On `[[1, 2], [3, 0], [4, 5]]` the step from 1 to 2 is a dead end. This shortcut returns 3, but the answer is 4.

### Cost

The time grows with the number of paths, because a cell is walked again for every path that reaches it. When numbers rise both right and down, the number of paths explodes as the grid grows. A 200 by 200 grid like that would never finish. The space is O(m × n), for the calls waiting on one long path.

## Count smaller neighbours, then peel from the bottom

The cell holding 5 had the same answer every time. We want to work out each cell once, so we need an order to do them in.

Turn the question round: what is the longest path that *ends* at each cell? Such a path arrives from a smaller neighbour. So a cell's length is one more than the best length among its smaller neighbours, once those are final.

The picture below draws every allowed step as an arrow.

<figure data-figure="arrows"></figure>

Every arrow goes to a larger number, so the arrows never form a loop. That means some cell is always ready to be finished.

For each cell, count its smaller neighbours. Cells with a count of 0 are final at length 1, and they go in a queue. Then take cells off the front, one at a time. Each one offers its length plus one to every larger neighbour. The neighbour keeps the largest offer, and its count drops by one. At 0, it joins the queue.

In the picture below, watch the cell holding 5. It gets an offer of 2 early, then a better one.

<figure data-figure="peel"></figure>

Taking things only when all they depend on is done is called a topological sort.

### Why it's correct

A cell joins the queue only after its last smaller neighbour has made its offer. So its length is final when it is read. Every path ends at some cell, so the largest length is the answer.

The near miss is letting a cell join after its first offer. In the fourth example, 5 would then be read at length 2, before the better offer arrives. The result would be 3, not 4.

### Cost

Each cell is taken once, and looks at no more than four neighbours. That is O(m × n) time. The lengths, the counts and the queue take O(m × n) space.

### The same idea with recursion

You can also keep the first approach and store each cell's answer the first time it is found. This is called memoization, and it costs the same O(m × n). But a path can run through all 40,000 cells, and that many nested calls is more than Python allows by default. The queue has no such limit.
