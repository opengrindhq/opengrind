## Sweep until nothing gets lower

We can't choose a cheap route, because we can't see any costs. The only way to learn a cell's cost is to step into it.

But steps are free while we explore, and every step can be undone. So we first **map every cell we can reach**, then look for the cheapest route on the map.

Call the start row 0, column 0, and count from there. From each cell, ask about its four sides. If a new cell can be entered, step in, write down its cost, and carry on from there. When no side is new, step back out. This is a depth-first search.

The picture below maps a small grid. Watch what the step back makes possible.

<figure data-figure="map"></figure>

If the walk never finds the target, return -1.

Now use the map. The start costs 0. Sweep over the cells again and again. In each sweep, every cell with a cost offers its neighbours a route through it: its own cost, plus what entering the neighbour costs. A neighbour keeps the lowest offer.

When can we stop? Watch the target's cost in the picture below.

<figure data-figure="sweeps"></figure>

We stop when a whole sweep lowers nothing. Then every cell costs at most any neighbour's cost plus what entering the cell costs. Add that up along any route, and the route can't be cheaper than the cost we found.

Each sweep reaches only one step further. In the test `snake-maze` all 5,050 open cells lie on one winding route, so it takes 5,050 sweeps. With V cells and E pairs of neighbours, that is O(V · E) time and O(V) space.

## Always take the cheapest waiting cell

The sweeps read the same cells thousands of times. We would like to go on from each cell once, when its cost is already final.

Which cost is final? Look at the cells that have a cost and are still waiting. **The lowest of them can't drop.** Any other way into that cell passes through another waiting cell. That one costs at least as much already, and every step adds at least 1.

So take the cheapest waiting cell, make its offers, and repeat. In the picture below, watch how long the 9 has to wait.

<figure data-figure="cheapest-first"></figure>

This is Dijkstra's algorithm. A min-heap, which always hands back its smallest item, holds the waiting cells.

In this question a cell's first cost is also its last. Every way into a cell adds the same amount, and the cheapest neighbour is taken first. The code still checks for an old, higher entry in the heap, as this algorithm usually needs to.

### Near misses

- **Returning the first route the walk finds.** The order of the directions picks that route, not the costs. The picture below shows it on `down-first-trap`.

<figure data-figure="first-route"></figure>

- **Taking a route with the fewest steps.** On `expensive-short-way`, the grid of the sweeps, it returns 10. The answer is 4.
- **Stopping the sweeps when the target first gets a cost.** That also returns 10 there, because the cheaper route takes more steps.

### Cost

The walk enters each cell once and steps back out once, so mapping takes O(V) moves. On `snake-maze` it goes thousands of cells deep, and nested function calls that deep can overflow the call stack. So the code keeps its own stack.

Each cell then goes through the heap once, at O(log V). The total is O(V log V) time, and O(V) space for the map, the costs and the heap.
