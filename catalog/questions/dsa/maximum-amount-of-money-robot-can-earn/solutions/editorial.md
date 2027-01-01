## Try every route

The robot can stop two robbers on its route. Should it stop the one in front of it, or save the tool for a worse one later? It can't know without looking ahead.

On one whole route, the choice is easy. All its robbers are in view, so stop the two who take the most.

So walk every route from start to finish. At the finish, stop the two worst robbers, add up the rest, and keep the largest total. The picture below does this on the fourth example, which has three routes. Each box at the bottom ends one of them.

<figure data-figure="every-route"></figure>

It is correct, because every route is tried and gets its best use of the tools. But the number of routes explodes: a 15 by 15 grid already has 40,116,600. The time is the number of routes times the O((m + n) log(m + n)) work to sort one. The space is O(m + n), for the route being walked.

## Track tools used cell by cell

Many routes meet in the same cell. From there on, they all have the same cells ahead. So we can compare them where they meet, and forget most of them.

The tempting rule is to keep one number for each cell: the largest total on arrival. The picture below tries it on the same grid. Watch the grid of tools used.

<figure data-figure="one-total"></figure>

It returns -4, but the answer is 4. Stopping a robber always looks better at once, so this rule spends both tools on the first two robbers. One of them took a single coin. When the robber who takes 9 comes, no tool is left.

A larger total with no tools left and a smaller total with a tool in hand can't be ranked yet. It depends on the robbers ahead. Two routes that have used the same number of tools can be ranked: whatever comes next, both have the same choices, so the larger total stays ahead.

So keep three totals for each cell, the best with 0, 1 and 2 tools used. A route enters from above or from the left. For each count, take the larger of those two totals. Then the cell has up to two choices:

- **Take its number.** The total changes by it, and the count stays.
- **Stop its robber,** if it has one. The total stays, and the count goes up by one.

The picture below fills the grid this way. Watch how the -1 is paid in the top row, and how that total wins at the end.

<figure data-figure="by-count"></figure>

The answer is the largest of the three totals in the last cell. Building answers from smaller ones already worked out is called dynamic programming. The number of tools used is part of the state, the facts we need to go on from a cell.

### Why nothing is missed

Every route into a cell comes through the cell above or the one to the left, and their totals are already right when we read them. We try both choices for every count. The only totals we drop are beaten by another with the same count, which can do everything the dropped one could.

Three details break a near-miss:

- **Counts that no route has.** At the start, no route has used a tool yet. Mark those totals as minus infinity, and the cells outside the grid too. With 0 in their place, `[[-1], [-2], [-3]]` returns 0, but the answer is -1.
- **The start cell.** It can hold a robber too. On `[[-7]]` the answer is 0.
- **The two neighbours.** Compare them count by count, as said above, never by their largest totals.

### Cost

Each cell does a fixed amount of work for three counts, so the time is O(m × n). A cell reads only the row above and the cell to its left, so the code keeps two rows, which is O(n) space.
