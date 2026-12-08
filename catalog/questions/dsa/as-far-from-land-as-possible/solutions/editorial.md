## Check each water cell

Take every water cell and measure its distance to every land cell. The distance that matters is the smallest of those, because a water cell's nearest land is the one that counts. The answer is the largest of these nearest distances.

On an open grid, the Manhattan distance is the number of steps you need, so this is exact. A 100 by 100 grid can have thousands of water cells and thousands of land cells. Checking every pair takes O(n^4) time and O(n^2) extra space for the two lists of cells. At this size it still fits the limit, so it is a fine first answer, and it is the approach to beat once the grid grows.

## Spread from all land cells at once

Start a search from every land cell together, each at distance 0. Each round takes the cells reached so far and gives every unvisited neighbour one more step. A water cell is first reached from the land cell nearest to it, so the step count it receives is its distance to the nearest land.

Walk through example 1, a 4 by 4 grid with its only land at row 1, column 3. The search reaches the three cells next to the land in one step, then the cells two steps away, and so on. The bottom left corner is reached last, after 5 steps, so the answer is 5.

Each cell enters the queue once and looks at four neighbours, so the work is O(n^2) time and O(n^2) space for the distance table.
