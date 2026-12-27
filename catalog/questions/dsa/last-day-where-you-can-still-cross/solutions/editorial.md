## Check each day in turn

Each flooded cell may cut one walk and leave another open. So you can't tell from one cell alone whether it ends the crossing.

Start with a smaller question: can you cross after one given day? Mark every cell that has flooded by then. A walk may start anywhere in the top row, so begin with all of its dry cells. From each reached cell, reach its dry neighbours, then look round those in turn. A queue, a first-in, first-out line, holds the cells still to look round. This is a breadth-first search.

If it gets to the bottom row, you can cross. If it runs out of cells first, you can't, because every dry cell you could walk to has been reached.

The picture below checks days 4, 6 and 5 of the fourth example. A good day sends us to a later one, and a bad day to an earlier one. Watch cell 5 lead nowhere on day 4, while cell 8, further along the top row, gets through.

<figure data-figure="one-day"></figure>

Now check day 1, then day 2, and so on. Stop at the first day that fails. A flooded cell never dries, so no later day can cross either.

<figure data-figure="each-day"></figure>

This is correct, but each check starts from nothing. Let N be the number of cells, `row * col`. One check takes O(N) time and there can be nearly N days, so the total is O(N²) time and O(N) space. For 20,000 cells that is up to 400 million cell visits.

## Binary search on the day

Flooding only takes dry cells away. So if you can cross after some day, the same walk was dry on every earlier day. And if you can't cross after some day, you can't on any later one.

The days are therefore a run of good days followed by a run of bad ones. We want the last good day, and one check in the middle settles a whole side.

Keep two days. `low` is a day we know is good, and `high` is a day we know is bad. Start `low` at 0, when everything is dry, and `high` at N, when everything is flooded. Then check `mid`, the day halfway between them.

- If you can cross after `mid`, move `low` up to `mid`.
- If you can't, move `high` down to `mid`.

Stop when `low` and `high` are neighbours, and return `low`. In the picture below, watch green grow from the left and red from the right until they touch.

<figure data-figure="halve-days"></figure>

Three checks were enough, where going day by day took six. Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

`low` is always a good day and `high` is always a bad one. Each check moves one of them and keeps that true. When no day is left between them, the day right after `low` is bad, so `low` is the last good day.

### Traps

A walk may start at any dry cell of the top row. In `top-left-first-2x3` the corner floods first, so starting only there returns 0. The answer is 4.

A walk may also have to go back up. In `needs-upward-step-5x5`, moving only down, left and right returns 10. The answer is 11.

Day `mid` floods the first `mid` cells of the list, no more and no fewer. In `example-1`, flooding one cell too few returns 5, and the answer is 4.

### Cost

One check looks at each cell and its four neighbours at most once, so it takes O(N) time. The range of days halves each time, so there are about log N checks: at most 15 for 20,000 cells. The total is O(N log N) time. The flooded cells, the reached cells and the queue take O(N) space.

### Another way: run the days backwards

Start with the whole grid flooded and dry one cell at a time, the last one first. Join each dried cell to its dry neighbours with union-find, a structure that keeps track of which items are in the same group. Add one extra item joined to the whole top row, and one joined to the whole bottom row.

Drying `cells[i]` gives the grid as it was after day `i`. The first time the two extra items share a group, `i` is the answer. This takes close to O(N) time, but there is more to write.
