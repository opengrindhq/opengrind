## Follow every route

The snake covers two cells, so one cell doesn't say where it is. We also need to know whether it lies flat or stands up. Call the two together a position: the snake's upper-left cell, and which way it lies.

The picture below shows the cells each move needs. A slide down and a turn from flat need the same two cells. So do a slide right and a turn from upright.

<figure data-figure="needs"></figure>

The simplest way is to try every move from the start, then every move from there. Each route ends at the goal or gets stuck. Keep the smallest move count among the routes that reach the goal.

No move goes up or left, so the snake could only go round in circles by turning on the spot. We skip a turn straight back, and every route ends.

The picture below does this on the fourth example. Each step follows one route to its end. Watch for the orange boxes: each is a position we had already tried.

<figure data-figure="every-route"></figure>

It is correct, because no route is skipped. But routes meet again and again, and each meeting repeats the work after it. Before each slide there are up to 4 choices: right or down, with or without a turn first. A route has fewer than 2n slides, so this can take O(16ⁿ) time. An open 100 by 100 grid would never finish. The space is O(n), for the calls along one route.

## Breadth-first search over positions

The fewest moves from a position to the goal don't depend on how the snake got there. So only the cheapest arrival matters, and every later one can be thrown away.

Every move costs 1. If we explore positions in order of their moves, the first arrival at each one is the cheapest. Start with the position 0 moves away, then those 1 move away, then 2, and so on. A queue keeps this order: take a position from the front, and add its new neighbours at the back. This is breadth-first search.

The picture below runs it on the fourth example. There are two grids of numbers, one for a flat snake and one for an upright one. Watch the turns: the cell stays the same, but the number is written in the other grid.

<figure data-figure="two-grids"></figure>

The snake stands up to pass the gap in column 1. It can't turn back until both cells beside it are empty. It comes up at the goal with 7 moves.

### Why it is correct

Positions leave the queue in order of their moves. So when the goal leaves it, no cheaper route can still be waiting. If the queue runs empty first, every position the snake can reach has been tried. The answer is then `-1`.

### What goes wrong

A turn needs two empty cells, not one. Checking only the cell beside the snake's upper half lets it swing through a wall. On the test `counterclockwise-trap` that search returns 9, but the goal can't be reached.

Marking a cell as visited, without saying flat or upright, also fails. A turn keeps the upper-left cell, so every turn looks like a repeat and is thrown away. On `turn-needed` that search returns -1, but the answer is 7.

### Cost

There are fewer than 2n² positions: one flat and one upright for each cell. Each enters the queue once and tries at most three moves. So this takes O(n²) time. The move counts and the queue take O(n²) space.
