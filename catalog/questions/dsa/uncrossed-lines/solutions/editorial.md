## Try every set of top numbers

Equal numbers are easy to spot. The hard part is choosing which ones to join, because one line can block several others.

The simplest way is to try every choice. Each top number is either picked or left out. Lines can't cross, so the picked numbers must appear in the bottom row in the same order. Walk the bottom row once to check. Keep the longest choice that passes. A choice no longer than the best so far can't beat it, so it is not checked.

The picture below runs this on a top row of `4, 7, 2` and a bottom row of `2, 4, 7`. Watch the last choice: all three numbers are in the bottom row, but their lines cross.

<figure data-figure="every-choice"></figure>

This misses nothing, because every set of lines uses some set of top numbers. But each extra number doubles the choices. For rows of `n` and `m` numbers, the time is O(2^n · (n + m)). At 500 numbers it never finishes. The space is O(n), for the choice being checked.

## Fill the table row by row

A quicker idea is to walk the top row and join each number to the first equal number still free. The picture below shows it going wrong.

<figure data-figure="first-match"></figure>

So we need a way to weigh joining a number against leaving it out. Look at the last number of each row, and call them `x` and `y`.

- **They differ.** `x` can't join `y`. If both had lines to other numbers, those two lines would cross. So at least one of them has no line, and we can leave it out.
- **They are equal.** Join them. The rest is both rows without their last numbers.

Either way, what is left is the same question on shorter rows. So we solve it for every pair of beginnings, shortest first, and keep each answer in a table. This is called dynamic programming. The question itself is the longest common subsequence of the two rows: the longest list of numbers found, in order, in both.

The cell in row `i` and column `j` is the answer for the first `i` top numbers and the first `j` bottom numbers. An empty beginning allows no lines, so its cells hold 0.

- If `x` and `y` are equal, the cell is the one up and left, plus 1.
- If they differ, the cell is the larger of the one above, which leaves out `x`, and the one to the left, which leaves out `y`.

The picture below fills the table one cell at a time. For each new cell, watch which earlier cell its value comes from.

<figure data-figure="beginnings"></figure>

The last cell covers both whole rows, so it is the answer.

### Why joining equal last numbers is safe

Take any best set of lines for the two beginnings. The last two numbers can't both have lines to other numbers, because those lines would cross. If one of them has a line, swap it for the line between the two. The count stays the same. If neither has a line, joining them adds one. So joining never loses.

### The traps

Copying the cell up and left when the numbers differ leaves out both numbers, when only one has to go. On `1, 2` and `2, 1` it returns 0, but the answer is 1.

For an equal pair, adding 1 to the cell above instead lets one number take two lines. On `4, 4` and `4` that returns 2, but the answer is 1.

### The cost

There are `n · m` cells, and each reads at most three others, so the time is O(n · m). That is 250,000 cells at most.

A cell only needs the row above and its own row. The code keeps one row, `best`, and overwrites it from left to right. The cell up and left would be lost that way, so the code saves it first, in `diag`. The space is O(m).
