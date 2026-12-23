## Try every walk

Each robot can go to a rich cell, but both can't be paid for the same one. So a good walk for one robot depends on what the other one does.

The simplest way is to try every pair of walks. Ask for the most cherries from a row down, with the robots in two given columns. Add up this row, counting a shared cell once. Then ask the same question for every pair of columns the robots can step to, and add the best answer.

The picture below runs this on the first example, one box for each question asked.

<figure data-figure="every-walk"></figure>

It is correct, because no pair of moves is skipped. But each robot has up to three moves, so a box can ask nine more. The boxes multiply by up to nine on every row. That is O(9^rows) time, and O(rows) space for the calls waiting on each other. Even 20 rows would never finish.

Most of those boxes are repeats. With a third row, several boxes ask about the same pair of columns, and each works it out from nothing.

## Track the two columns, row by row

A tempting shortcut lets each robot step to the richest cell it can reach. The picture below tries that rule.

<figure data-figure="greedy"></figure>

So the two walks must be chosen together. The brute force did that, but it kept working out the same pair again. How the robots got to a pair of columns doesn't matter for what comes next. The picture below shows two teams that reach one pair in different ways.

<figure data-figure="same-pair"></figure>

So go down the field a row at a time. For each pair of columns, keep only the best total so far. A robot shifts at most one column, so a pair can only come from nearby pairs in the row above, nine at most. Take the best of those and add this row's cherries.

Keeping the best answer for each small state, and building the next ones from it, is called dynamic programming. The picture below fills one small table for each row of the fourth example. Watch which cells are blue: those are the pairs the new one can come from.

<figure data-figure="pair-table"></figure>

The answer is 27. The left robot takes 1, 5 and 6, and the right robot takes 2, 4 and 9.

### Why nothing is missed

Every walk that ends in a pair came through one of its blue pairs. We check them all, so the best one is found. The walks we dropped were behind another walk standing in the same two cells, so they could never win.

### Two traps

When the columns are equal, add the cell once. On `[[1, 1], [0, 100]]`, counting it twice returns 202, but the answer is 102.

Some pairs can't be reached, the dots in the picture. Mark them with a value no total can have, such as -1. A 0 would look like a real total of no cherries, and a walk could start from a pair where no robot can be.

### Cost

Each row has cols² pairs, and each pair looks at nine at most. That is O(rows × cols²) time, about 3 million looks for a 70 by 70 field. A row's table needs only the one before it, so two tables are kept: O(cols²) space.
