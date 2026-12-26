## Map the grid first, then count moves on the map

We need the shortest route through a grid we can't see. We only learn about the four cells around the one we stand on.

Suppose we could see it. The direct way is to try every route and keep the shortest. That is hopeless: an open grid of only 6 by 6 has 1,262,816 routes from corner to corner that never repeat a cell.

So we do two jobs, one after the other. **Moves made while exploring don't count, and each can be undone.** So we first map every cell we can reach. Then we look for the fewest moves on the map, where we can go back to any cell without walking there.

### Make the map

Call the start row 0, column 0, and count from there. Up and left give negative numbers, which is fine.

From each cell, try its four sides. If a side is open and not on the map, move there, write it down, and go on from there. When no side is new, step back the way you came. This is a depth-first search. Watch the dead end in the picture below, and what lies beyond the target.

<figure data-figure="map"></figure>

If the walk never meets the target, no route exists, so return -1.

### Count the moves

Give the start the number 0 and put it in a line of waiting cells. Take the first cell in line. Each open cell next to it that has no number gets one more, and joins the end of the line. Repeat until no cell waits.

<figure data-figure="measure"></figure>

This is a breadth-first search, and the line is a queue. Each cell gets a number once.

Why is that first number the fewest? The line runs from low to high, so nearer cells are always taken first. If a shorter route into a cell existed, its last stop would be nearer, and taken earlier. It would have given the cell its number then.

### Near misses

- **Returning the first route the walk finds.** The order of the directions picks that route, not its length. On `dfs-trap` it returns 8, and the answer is 2.

<figure data-figure="first-route"></figure>

- **Counting rows and columns to the target.** That ignores the walls. In the second example the target is 3 columns away, but the wall forces 5 moves. On `maze-detour` it returns 4 instead of 12.
- **Ending the walk at the target.** The map then misses cells, and a shorter route may run through them. On `random-large` this returns 678 instead of 592.
- **Moving into a cell before looking at the map.** The code then steps in and out of cells it knows. On `open-large`, 500 by 500 with no walls, that breaks the limit of 2,000,000 calls. Looking at the map first needs about 1,002,000.

### Cost

The walk moves into each cell once and back out once, and asks about each side only if it is new. The count takes each cell once. With m rows and n columns, that is O(m · n) time.

The map, the numbers and the queue hold each cell once, so space is O(m · n) too. The walk can go very deep: `snake-large` is one winding path of over 125,000 cells. Nested function calls that deep can overflow the call stack, so the code keeps its own stack.
