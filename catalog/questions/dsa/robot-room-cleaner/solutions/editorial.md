## Explore each branch, then walk back out

The robot learns one thing at a time: whether the move it just tried worked. It can't see the room, and it can't jump to a cell it noticed earlier. To reach any cell, it has to walk there.

The simplest rule is to step into any open cell that isn't clean yet. When there is none, stop. The picture below runs that rule on a corridor of seven cells, with the robot in the middle.

<figure data-figure="stuck"></figure>

The robot walks to the right end and gets stuck there. The three cells on the left were always open, but the robot never comes back for them.

### Undo the step

There is always one way out of a cell: the way the robot came in. That side must be open, because the robot just walked through it. So the robot can turn round, move once, and stand in the earlier cell again. Then that cell goes on with its next side.

This needs two pieces of memory:

- **The record** is a set of every cell cleaned so far. The robot doesn't know its place in the room, so it calls its first cell row 0, column 0. Each move that works adds or takes away one row or one column.
- **The way back** is a stack: a list where the last cell added is the first one taken off. It holds the cells that are still waiting, and the direction the robot took into each.

The picture below shows the robot's own knowledge on the third example, one try at a time. Watch what happens when a cell has no side left to try.

<figure data-figure="walk"></figure>

After stepping back, the robot faces the opposite way from when it went in. So the code keeps `facing` up to date after every turn, and `face(d)` turns the robot until it faces side `d`.

Going as deep as you can and then stepping back is called depth-first search. Undoing a step to try the next choice is called backtracking.

### Skip what is in the record

In an open room, cells can be reached from several sides. The picture below shows a whole room. Watch the third cell the robot steps into: its left side leads back to the start.

<figure data-figure="record"></figure>

Without the record, the robot can't tell a cleaned cell from a new one. It keeps stepping into old cells until its million commands run out.

### Why no cell is missed

A cell is done only when each of its four sides was tried or was in the record. So every open cell beside a cleaned one is cleaned too. Every open cell can be reached from the start, step by step, so that covers the whole room.

One near-miss is to step back without turning round first. The robot then moves the wrong way or bumps a wall, and its count of rows and columns no longer matches where it stands. On `plus-shape` that version never finds two of the four arms.

### Cost

For a room of m rows and n columns, time is O(m × n). Each open cell is entered once and left once, with at most four tries and a few turns. The most any test takes is about 122,000 commands, well under the million allowed.

Space is O(m × n) for the record and the stack. In one long corridor, thousands of cells wait at once. Written as one recursive call per cell, that could overflow the call stack, so the code keeps its own list.
