## Search outward from cell 0

Each cell gives you up to three moves, and the right one isn't always forward. Sometimes you must step back to get past an obstacle.

A first idea is to go forward whenever you can: take the jump if it lands on a safe cell, or else step right. The picture below tries this on the second example.

<figure data-figure="never-back"></figure>

The walk jumps to cell 3 and gets stuck. The way out is a step back to cell 2. So one walk with a fixed rule isn't enough: from every cell we get to, all three moves must be tried.

Trying every route from the start has its own problem. A step right and a step left bring you back to where you were, so some routes never end.

### Try each cell once

The moves out of a cell depend only on where it is, not on how you got there. A second visit offers the same three moves as the first. So one visit to each cell is enough.

Mark a cell the first time you land on it. Keep a line of marked cells whose moves haven't been tried, called `waiting` in the code. Then repeat:

- Take the cell at the front of the line. If it is the last cell of the row, return `true`.
- Otherwise, work out where its three moves land.
- If a landing is inside the row, safe and not marked, mark it and put it at the back of the line.

The picture below runs this on the same example. Watch cell 3, where the first idea got stuck.

<figure data-figure="walk"></figure>

This is a graph search: the cells are the nodes, and the moves are the links between them. Taking the oldest waiting cell first makes it breadth-first search.

### When no cell is waiting

The fourth example has a safe last cell, but three obstacles stand before it. A jump of 3 passes over only two cells. Watch cell 4: two different cells lead to it, and it waits only once.

<figure data-figure="runs-out"></figure>

### Why it's correct

A cell gets a mark only when an allowed move lands on it. So `true` always comes from a real route.

Suppose the line empties instead. Then all three moves of every marked cell have been tried. Each one landed on a marked cell, on an obstacle or outside the row. No route can leave the marked cells, and the last cell isn't one of them, so `false` is right too.

The marks are also what makes the search stop. In `blocked-end`, the last cell is an obstacle. Without marks, the search moves between the first four cells forever.

Check both ends of the row before you read a cell. In `big-jump-row`, the jump is 10 and the row has only 4 cells, so every jump lands outside. The left end is easier to miss: in Python, index -1 reads the last cell. In `jump-lands-on-end`, the step left from cell 0 then marks the last cell by mistake, so the real jump to it is ignored. The answer comes out `false` instead of `true`.

### Cost

Each cell joins the line at most once, and we check three landings when we take it. That is O(n) time for `n` cells, whatever `m` is. The marks and the line take O(n) space.
