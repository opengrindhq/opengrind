## Walk one cell at a time

The rules of the walk are easy to follow. The hard part is the size: one call can ask for 100,000 steps, on a grid that is at most 100 cells wide.

Start by doing exactly what the question says. Keep the robot's cell and the way it faces. For each step, look at the cell ahead. If it is off the grid, turn counterclockwise. Then move one cell.

The picture below walks the first example. Watch the two corners: the robot turns when the next step is blocked, not when it arrives.

<figure data-figure="cell-by-cell"></figure>

That timing is the easiest thing to get wrong. The next picture turns the robot as soon as it reaches an edge. On a 3 by 3 grid, two steps end on the corner, and `get_dir` gives the wrong answer.

<figure data-figure="early-turn"></figure>

The walk is correct, because it copies the rules. Its time is O(total num), one move for every step asked for. With 10,000 calls of 100,000 steps, that is a billion moves, which is too slow. It stores only the cell and the direction, so the space is O(1).

## Walk the border as one loop

The robot starts on the border and turns only at the edge of the grid. So it never enters the middle, and it goes round the border in the same order every time.

That means one number can say where it is: how many steps it has taken around the border. The picture below numbers the border cells that way, then colours each side by the way the robot faces there.

<figure data-figure="one-loop"></figure>

The robot faces the way it moved to enter a cell. So each corner belongs to the side that ends on it.

A full lap brings the robot back to the same cell. The border has `2 × (width + height) − 4` cells: the four sides added up, minus the four corners that were counted twice. Keep one count `s`. For `step(num)`, add `num` and keep the remainder after dividing by the number of border cells. This is modular arithmetic, `%` in code.

The picture below runs the fourth example. Each row of numbers is one lap, so a total and its remainder are always in the same column.

<figure data-figure="drop-laps"></figure>

To answer `get_pos` or `get_dir`, turn `s` back into a cell. Compare it with the counts at the corners to find the side. The steps past the last corner say how far along that side the robot is.

<figure data-figure="read-cell"></figure>

### Why it's correct

Every step moves the robot to the next border cell, even a step that starts with a turn. So `s` steps from the start always end on cell `s`, and full laps change nothing.

The start cell is the one exception. Before any step the robot faces East there. After a full lap it arrives from above, so it faces South. Its count is 0 both times, so the code also remembers whether the robot has moved. The second example catches this: four steps on a 2 by 2 grid end at `(0, 0)` facing South.

### Cost

`step` is one addition and one remainder. `get_pos` and `get_dir` make at most four comparisons. So every call is O(1) time, however large `num` is. The robot is a few numbers, so the space is O(1).
