## Search from every empty cell

The best cell has to be close to every building at once. Obstacles and other buildings get in the way, so you can't work out a distance from the positions alone. You have to walk it.

The simplest way is to try every empty cell as the house. Walk out from it over empty land, one step further each time, and note each building the first time you meet it. If the search meets all the buildings, add up the steps. Keep the smallest total.

The picture below does this on the first example. Rows and columns count from zero. Watch the blue cells, the land each search walks.

<figure data-figure="each-cell"></figure>

This is correct, because every possible house is measured. But the searches repeat each other. An open 50 by 50 grid has about 2,500 empty cells, and each one starts a search over about 2,500 cells. That is more than six million cells visited.

In general the time is O((m·n)²). One search is kept at a time, so the space is O(m·n).

## One search from each building

A walk is just as long in the other direction. So turn the search around: start at a building, and one search measures its distance to every empty cell it can reach. Six buildings on that open grid need six searches, not 2,500.

Each search keeps a queue, a line where cells join at the back and leave from the front. Take the front cell off. Every empty neighbour with no distance yet gets one step more and joins the back. This is breadth-first search.

The picture below runs all three searches of the first example, one cell at a time.

<figure data-figure="searches"></figure>

Cells leave the queue in order of distance. So the first distance a cell gets is its shortest, and it never changes.

### Add the searches up

Each cell keeps two numbers: the total of its distances so far, and a count of the buildings that reached it. The next picture shows the same run again, one whole search per step. Follow the cell at row 1, column 1.

<figure data-figure="add-up"></figure>

### Trust a total only when its count is full

A small total can mean a cell is close to everything. It can also mean a building never reached it. The count tells the two apart. In the last picture, watch the cell at row 1, column 3.

<figure data-figure="pick"></figure>

Its total of 1 is the smallest, but two buildings are missing from it. A solution that skips the count check returns 1 here, and the answer is 4. It also returns 1 on test `edge-walled-off`, where the answer is -1.

### Why straight-line distance fails

It is tempting to add up rows apart plus columns apart, with no search at all. On test `edge-detour-around-wall`, two obstacles stand between the buildings. That shortcut returns 4, but the shortest total walk is 6.

### Cost

Let B be the number of buildings. Each search visits a cell at most once and looks at four neighbours. So the time is O(B·m·n). The two grids of totals and counts, the distances and the queue each hold at most m × n entries, so the space is O(m·n).

If a grid has more buildings than empty cells, starting from the empty cells means fewer searches. Both ways give the same answer.
