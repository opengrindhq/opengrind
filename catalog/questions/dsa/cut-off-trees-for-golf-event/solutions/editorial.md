## Breadth-first search between consecutive trees

The shortest trip through many trees looks like a route to plan: which tree first, and which way round? But you have no choice of order. The heights decide it.

So the trip splits into legs. The first goes from the start to the shortest tree, the next from there to the second shortest, and so on. Every leg ends on its tree, however you got there. One leg can't help or hurt the next, so the best trip is the best of each leg, added up.

### How long is one leg?

A leg between two cells looks easy to measure: count the rows and columns between them. The picture below tries that on the fourth example. Watch the second arrow.

<figure data-figure="straight-count"></figure>

The count ignores obstacles. It gives 5 steps, but the answer is 7. We have to look for the real way round.

### Search outward from where the leg starts

Give the leg's first cell the number 0. Every open neighbour is 1 step away, their new neighbours are 2, and so on, until the tree gets a number. That number is the length of the leg.

A queue keeps this order. It is a line where cells join at the back and leave from the front. Take off the front cell. Each open neighbour with no number gets one more, and joins the back. This is breadth-first search.

The picture below runs it for all three legs. Watch the second one go back and around the obstacle, through the cell of tree 4.

<figure data-figure="search-legs"></figure>

A tree that isn't cut yet is only a number above 1. The search steps on any cell that isn't 0. Cutting a tree changes nothing about where you can walk, so the code never edits the forest.

### Why each leg is the shortest

The queue starts with one cell, numbered 0. A cell numbered `k` only adds cells numbered `k + 1`, at the back. So cells leave the queue in order of their numbers. The first cell to reach a neighbour gives it the smallest number it can have.

If the queue runs empty before the tree gets a number, no path leads there. The answer is then -1 for the whole trip, even if other trees can be reached.

### Traps

Don't treat taller trees as obstacles. On test `walk-through-tree-trap`, tree 10 stands between the start and tree 2. Blocking it returns -1, but the answer is 3.

Check the start cell first. On test `start-blocked`, it is an obstacle, so the answer is -1. A search that never looks at its own first cell walks off it and returns 1.

Use fresh numbers for each leg. Numbers left from the last leg count steps from the wrong cell.

A leg can also take no steps. When the start cell holds the shortest tree, that tree is cut where you stand.

### Cost

Say the grid has `m` rows and `n` columns, with `T` trees. One search gives each cell a number at most once and looks at four neighbours, so it takes O(m × n) time. There is one search per tree, so the total is O(T × m × n). Sorting the trees takes O(T log T), which is smaller.

The step numbers and the queue take O(m × n) space. The list of trees has at most one entry per cell, so it fits in the same O(m × n).
