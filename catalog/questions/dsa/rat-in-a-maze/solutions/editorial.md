## Walk every route and undo each step

A move that looks good can lead to a dead end three cells later. And one route isn't enough: we need all of them. So the rat has to try every way through the maze.

A first idea is to write out every string of `D`, `L`, `R` and `U`, then check which ones are routes. Even a 5 by 5 maze can need 24 moves, and there are about 280 trillion strings that long. Almost all of them hit a wall in the first few moves.

So build the string one move at a time, and only take moves that work. A move works when it leads to an open cell that this route has not used.

### Mark, go on, then free

To know which cells the route has used, keep a grid of marks called `seen`. Mark a cell on the way in. When every move from it has been tried, step back, free the cell and drop its letter.

The picture below does this on the smallest open maze, the first example. Watch the bottom-right cell: it is used, freed, then used again.

<figure data-figure="mark-and-free"></figure>

The marks belong to one route, not to the whole search. A cell only has to be avoided while the current route passes through it.

This is called backtracking: make a choice, go deeper, then undo the choice and try the next one.

### The whole search

The fourth example is bigger and has dead ends. The picture below shows each cell the rat steps into. The path from the top of the tree to the current box is the current route.

<figure data-figure="whole-search"></figure>

Look at row 0, column 1. The rat first gets there by going up from the middle, and it is a dead end. Later it gets there from the start, and that way leads to the second route. The same cell can fail on one route and work on another.

### Why it's correct

In each cell the search tries all four moves. It skips a move only when no route may take it. So every route is reached. Two routes differ at some move, so they end in different boxes of the tree, and none is saved twice.

Two mistakes break this. The first is forgetting to free a cell. The picture below shows it on the first example.

<figure data-figure="never-freed"></figure>

The second is moving only down and right, because those moves head for the end. On `[[1, 0, 0], [1, 1, 1], [1, 1, 1]]` that misses `DDRURD`, which has to go up.

Check the first cell before starting. If it is blocked, there is no route. The end cell needs no check of its own, because the rat never steps into a blocked cell.

### Cost

The rat has at most four moves in each cell, and a route holds at most `n * n` cells. So the time is at most O(4^(n*n)). The real count is far smaller, because walls, edges and used cells rule out most moves. A fully open 5 by 5 maze has 8,512 routes.

The marks, the current route and the calls in progress each hold at most one entry per cell. So the space is O(n*n), not counting the routes returned.
