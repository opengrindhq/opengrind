## Walk every path

A path can start at any cell and turn at every step. Paths also share cells, so we can't count them by counting cells.

The simplest way is to walk them all. Start at a cell, then step to each bigger neighbour, and on from there. Each time we land on a cell, we have finished walking one more path. It is the path from the start to that cell. So the number of landings is the number of paths.

The picture below does this on the fourth example, one start at a time. Watch the bottom grid, which counts how often each cell is walked onto.

<figure data-figure="every-path"></figure>

This is correct, because every start and every allowed step is tried. A path always climbs, so each walk ends.

### Cost

The time grows with the number of paths, and paths multiply. When numbers rise both right and down, most cells offer two ways on, and each of those offers two more. The largest grids would never finish. The space is O(m × n): two grids of counts, and the cells waiting to be walked.

## Sort the cells, then extend the counts

The cell holding 6 was walked onto eight times, and nothing new was learned after the first. We want to work each cell out once.

So ask a smaller question: how many paths *start* at this cell? The picture below draws every allowed step as an arrow.

<figure data-figure="arrows"></figure>

A path from a cell either stops there or goes on into a bigger neighbour. If it goes on, the rest of it is a path that starts at that neighbour. So a cell's count is 1, plus the counts of its bigger neighbours.

Those counts must be ready first. Every arrow goes to a bigger number, so take the cells from the biggest number to the smallest. The answer is the sum of all the counts.

In the picture below, blue cells are the bigger neighbours. Watch the 3, which adds up two of them.

<figure data-figure="extend"></figure>

Working out each small answer once and building on it is called dynamic programming.

### Why it's correct

Each path has one starting cell, so it is counted in one place. Paths that take different first steps are different, so adding the neighbours' counts never counts a path twice. Two routes to the same cell are two paths, and both should count.

Equal cells can come in any order, since no path steps between them. The near miss is using an equal neighbour's count. On `[[2, 2]]` that returns 3, but the answer is 2.

### Keep the numbers small

Take the remainder after each cell. Four neighbours' counts can add up to about 4 billion before the remainder. In C++ and Java, that sum needs a 64-bit integer.

### Cost

Sorting the m × n cells takes O(mn log(mn)) time. After that, each cell looks at no more than four neighbours. The sorted list and the counts take O(mn) space.

### The same idea with recursion

You can also start from any cell, ask its bigger neighbours for their counts, and store each count the first time it is found. This is called memoization, and it takes O(mn) time with no sort. But one path can run through all 100,000 cells, and that many nested calls can overflow the call stack.
