## Try every pair of routes

A robot's route is fixed by the one column where it moves from the top row to the bottom row. So there are `n` routes for the first robot, and `n` for the second.

For each first route, zero the cells it takes. Then try each second route, summing the points it collects, and keep the best. Finally keep the first route that leaves the second robot the least. This is correct, since it checks every possibility. It costs about n³ steps: each of the n first routes tries n second routes, and each of those sums up to n cells.

## One sweep for each first route

Once the first route is fixed, the second robot's best route can be found in one pass. Keep a running total of the points on the top row so far, and the points still ahead on the bottom row. At each column, the second robot's route can change rows, and its total is the top part so far plus the bottom part still ahead. Taking the largest over the columns gives its best. This drops the cost to about n² steps.

## Compare the two leftover totals at each turn

Look at the first robot's turn more closely. If it drops from the top row at column `j`, it takes the top cells up to `j` and the bottom cells from `j` on. What remains is the top row right of `j` and the bottom row left of `j`. The second robot can collect from either side, but not both, so it gets the larger of the two totals.

The first robot wants that larger total as small as possible. Move `j` one column to the right and both totals change by one cell. So walk `j` from left to right, keep both totals up to date, and track the smallest result. Each step costs constant work, for O(n) time and O(1) extra space.

Walkthrough on `grid = [[6, 2, 9], [4, 8, 1]]`. The top row sums to 17. At column 0, the top points right of it total 11 and the bottom points left of it total 0, so the second robot gets 11. At column 1, the top points right of it total 9 and the bottom points left of it are just the 4 at column 0, so the second robot gets max(9, 4) = 9. At column 2, the top points right of it total 0 and the bottom points left of it total 4 + 8 = 12, so the second robot gets 12. The smallest of 11, 9 and 12 is 9, which is the answer.
