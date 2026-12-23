## Check the whole wall list before every cell

The rules are easy to read and easy to break. A robot that meets a wall in the middle of a move must stop before it. It loses the rest of that move, but not the commands after it.

So do what the robot does, one cell at a time. Work out the next cell. If it is a wall, end this move. If not, step there and see whether `x * x + y * y` is the largest so far.

The heading is two numbers, `dx` and `dy`, that each step adds to `x` and `y`. North is `(0, 1)`. A right turn makes `(dx, dy)` into `(dy, -dx)`, and a left turn makes it into `(-dy, dx)`. That covers all four headings with no chain of ifs.

The picture below runs the fourth example, one command a step. Watch the third command: it asks for four cells and gets two.

<figure data-figure="by-command"></figure>

The answer is 13, from a cell in the middle of the walk. That is why the largest value is kept at every cell, and not read off at the end.

How does the code know that a cell is a wall? The simplest way is to compare it with every wall in the list. The next picture runs the same walk one cell at a time, and counts those comparisons.

<figure data-figure="scan-cost"></figure>

Eight cells and four walls fill the table. A walk of 90,000 cells with 10,000 walls could need 900 million comparisons. That is O(s × m) time, where `s` is the number of cells asked about and `m` the number of walls. It takes O(1) extra space.

## Walk cell by cell with the walls in a hash set

The walk itself is short. A move is at most 9 cells, so 10,000 commands ask about at most 90,000. Only the wall check is slow, and the question it asks is always the same: is this cell in the list?

A hash set is made for that question. Put every wall in it once, as a pair `(x, y)`. Then each check is one lookup, however many walls there are.

The picture below repeats the walk. Watch the table: one lookup takes the place of each column of comparisons.

<figure data-figure="one-lookup"></figure>

### Why it's right

The code asks about each cell before the robot enters it. So the robot never stands on a wall and never passes one. Every cell it does enter is measured, so the largest value can't be missed.

A wall on the origin needs no special case. The code asks only about the next cell, never the one the robot is on. So that wall matters only when the robot tries to come back.

### The jump that misses a wall

It is tempting to jump straight to the end of a move and check only that cell. The picture below does so on the same example.

<figure data-figure="jump-over"></figure>

The landing cell is free, so the wall before it is never seen. The code returns 25, and the right answer is 13. The test `wall-up-the-lane` catches the same mistake.

### Cost

Building the set takes one insert for each wall, and the walk takes one lookup for each cell. That is O(s + m) time, and O(m) space for the set. The C++ code uses an ordered set, whose lookups take O(log m) steps, still only about 14 for 10,000 walls.
