## Try every path

The hard part is that the cheapest next cell isn't always on the cheapest path. A step only sees one column ahead, and a cheap cell can lead to costly ones.

The picture below shows it going wrong. From the start, the path always steps to the cheapest cell in reach that can still get to the end. Watch the first step: it saves 1, and the path never makes up for it.

<figure data-figure="cheapest-next"></figure>

So no move is safe to pick by its own cost. The simple fix is to try them all. From a cell, ask each cell you can move to for the cheapest cost from there to the end. Add this cell's own cost to the smallest answer.

Every path stops in the last column. The end answers with its own cost. Any other cell there answers infinity, because no path gets to the end from it.

Step through the picture. Watch the orange and blue boxes: two of the cells are worked out twice, and their answers never change.

<figure data-figure="every-path"></figure>

This is correct, because every path is one route down the tree. It is also slow. Each new column can multiply the number of paths by three, which is far too many for 100 columns. That is up to O(3ᵐ) time. The recursion goes one call deep per column, so it takes O(m) space.

## Fill the matrix column by column

The tree repeats work because it asks about the same cells again. So work out one number for each cell, once: the cheapest cost of any path from the start to that cell.

A path comes into a cell from the column before, from the row above, the same row or the row below. At the top or bottom edge, one of those is missing. Whichever way the path came, it pays for this same cell next. So only the cheapest way in can win:

- cost to reach a cell = its own cost + the smallest cost among the cells that can move into it

In the first column, only the start can be stood on. The other cells there begin at infinity, so they never win.

Step through the picture. The blue and orange cells can move into the purple one, and orange has the smallest cost. Watch the first new column: the top cell stays at infinity, because one move can't climb that far.

<figure data-figure="costs"></figure>

The greedy walk paid 3 for its first step. Here both choices keep their costs, 6 and 5, until a later column shows which one was worth it.

No cheaper path is lost by keeping one number per cell. If a path came into a cell at a higher cost, we could swap in the cheaper way there. The rest of the path would stay the same, and the total would go down. This is dynamic programming: each answer is built from smaller answers that are already final.

Four mistakes break it, and the picture's example catches each one. Its answer is 10.

- **Zero for cells you can't reach.** Paths can then begin in the wrong row for free. That gives 8.
- **Reading past the edge.** The top row has nothing above it. In Python, index -1 quietly reads the bottom row instead. That gives 9.
- **Forgetting the down-right move.** A path that climbs can never come back, so only the bottom row is left. That gives 21.
- **Changing the costs while reading them.** The code reads `before` and writes `best`. With one list for both, the cost above already belongs to the new column. That gives 21 too.

The answer is the cost of the bottom-right cell, not the smallest cost in the last column. A path that stops in another row never reached the end.

Each of the n × m cells looks at three costs at most, so this takes O(n · m) time. A column reads only the column before it, so two columns of costs are enough. That is O(n) space.
