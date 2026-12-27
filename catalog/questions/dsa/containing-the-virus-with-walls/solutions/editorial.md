## Work day by day, walling in the most threatening region

There is no formula to find here. Which region you wall in today changes what the virus looks like tomorrow. So we play the days out, and the hard part is keeping two counts apart.

### Two counts for each region

Every region has two numbers, and they do different jobs:

- **Clean cells threatened:** how many clean cells it would infect tonight. This decides which region to pick.
- **Walls needed:** how many sides it shares with clean cells. This is what we add to the answer.

They are often different. One clean cell can touch the same region on two, three or even four sides. It can be infected only once, but each of those sides needs its own wall.

So visit every cell of the region and look across its four sides. Each time a clean cell is beyond, add one wall. Put the clean cell itself in a set, which keeps it once however often we meet it.

The picture below does this on the fourth example. Watch the clean cell in the middle: it joins the list once and gets three walls.

<figure data-figure="sides"></figure>

To visit a whole region, start at one infected cell and keep moving to infected neighbours not seen yet. This is a depth-first search, also called a flood fill. Its stack holds the cells still to visit.

### Play one day

Each day has four parts, and their order matters:

1. Scan the grid row by row. Each infected cell not seen yet starts a new region, so regions come out in the order the tie rule wants.
2. Find both counts for every region, before anything changes.
3. Pick the region that threatens the most clean cells. Replace the best so far only when a later region threatens strictly more. Add its walls to the total, and mark its cells `2`.
4. Let every other region infect the clean cells in its set.

The `2` means "walled in". It isn't `1`, so it never spreads or joins a region. It isn't `0`, so nobody infects it or builds a wall against it.

The picture below plays the first example. At each step, compare the grid that morning, on the left, with the grid now, after the night. On the second day, look at the two counts in the table.

<figure data-figure="days"></figure>

### Why it's correct

The rules leave no choice: each day names exactly one region to wall in, and everything else spreads. We follow them in order, so the grid after each night is the real one.

Regions must be found again each morning, because regions that spread can join. In the first example, three of them become one region of 10 cells. Yesterday's counts would be wrong for it.

The loop ends because each day walls in at least one infected cell for good. It stops when no region threatens a clean cell.

Two slips are easy to make. Adding clean cells instead of sides gives 2 on test `trap-two-pockets`, where the answer is 6. Letting a later region win a tie gives 3 on test `trap-reading-order`, where the answer is 4.

### Cost

Take a grid of m rows and n columns. One day reads each cell a fixed number of times, so it costs O(m·n). Each day walls in at least one cell, so there are at most m·n days. That gives O(m²·n²) time in the worst case. On a 50 by 50 grid regions join up quickly, so the real number of days is far lower.

The copy of the grid, the seen cells and the sets of threatened cells take O(m·n) space. A clean cell can be in the sets of at most four regions.
