## Scan the last K stairs

The frog can take many routes, and a cheap first jump may lead to expensive ones later. So no single jump is safe to pick by its own cost.

Trying every route would work, but it is far too slow. Even when `k` is 2, each extra stair makes the number of routes grow by more than half.

Look at the end of a route instead. The frog lands on the last stair with one jump, and that jump started at most `k` stairs back. The picture below marks those stairs when `k` is 2.

<figure data-figure="last-jump"></figure>

Suppose we already knew the least cost to reach each of them. Then we would add the last jump to each and keep the smallest total. How the frog got to those stairs doesn't matter, only what it paid.

The same holds for every stair. So keep a list `cost`, where `cost[i]` is the least total to reach stair `i`. Stair 0 costs nothing. For each later stair, try every stair in reach:

`cost[j] + |heights[i] - heights[j]|`

Step through the picture, which runs the first example. The orange band is the height difference one jump pays. The row below holds the costs found so far. Watch stair 3: one way in costs 5, the other costs 3, and only the 3 is written.

<figure data-figure="fill"></figure>

The answer, 3, is the cost under the last stair. Solving each smaller question once and storing its answer is called dynamic programming.

### Why nothing is missed

Every route to a stair ends with a jump from one of the stairs we tried. The frog only moves forward, so each of those stairs has its final cost before we read it. The smallest total is therefore the cheapest route.

### The jumps in between count too

It is tempting to try only the shortest jump and the longest one. The picture below runs that idea on heights 0, 5, 0, 7, 1 with `k = 3`.

<figure data-figure="full-jumps"></figure>

It returns 9, but the answer is 1. The cheap route uses jumps of 2 stairs, so every length from 1 to `k` must be tried.

The start of the scan needs care as well. The first stair to try is `max(0, i - k)`. Starting one stair further back allows a jump that is too long. On heights 5, 3, 8, 1, 9, 2, 7 with `k = 3`, that returns 4 instead of 6.

### Cost

There are `n` stairs, and each one looks back at up to `k` others. That is O(n · k) time. With 10,000 stairs and `k = 100`, it is about a million small steps. The list of costs takes O(n) space.
