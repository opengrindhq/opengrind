## Try every group of lines, smallest first

One line can pass through many points. But a point can be on several of those lines, and it isn't clear which ones belong together.

Start with the lines worth drawing. Two points fix a line, and that line covers every other point on it too. So take each pair of points, collect all the points on its line, and keep each different line once.

A line that holds one point is never needed here. Turn it to pass through a second point, and it covers at least as much.

Then check every group of these lines: each line alone, then every two, then every three. Stop at the first group that misses no point. The picture below does this on the first example, with the points named A to D in order.

<figure data-figure="every-group"></figure>

The answer is right, because every smaller group has already failed. A single point has no pairs, so return 1 for it.

The number of groups grows fast. Ten points can make 45 lines and need 5 of them, and there are about 1.2 million groups of 5. Sixteen points can make 120 lines and need 8. That is about 840 billion groups. In general it is at most O((3n)^(n/2)) time, with O(n²) space for the lines.

## Cover the lowest uncovered point

A quick idea is to always take the line that covers the most points still left. The picture below tries it on the fourth example.

<figure data-figure="fullest-first"></figure>

It uses four lines where three are enough. A full line can break up several better ones, so we can't choose by size.

Look at one point instead. Take the first point in the list that no line covers yet, the lowest uncovered point. **Some line in the answer must cover it, so only lines through that point need trying.** The order of drawing lines never changes what they cover, so this line can come next.

Two different starts may cover the same points. What is left to cover is then the same, so only the smaller count matters. We keep one number for each set of covered points: the fewest lines that reach it.

In the picture below, each step takes one set and draws every line through its first missing point. Only seven of the 16 sets can come up, because A is always covered first, and any line through A and C also holds B. Watch the last column. All four points are first covered with 3 lines, and then with 2.

<figure data-figure="covered-sets"></figure>

### One number for each set

Give each point one bit of a number: 1 for A, 2 for B, 4 for C, 8 for D. The set ABC is then 1 + 2 + 4 = 7. The bitwise OR of two sets, `mask | line`, holds every point in either.

So the counts fit in a list indexed by that number. Such a number is called a bitmask, and keeping the best answer for each one is bitmask dynamic programming.

### Which points are on a line

Point `k` is on the line through `i` and `j` when the steps from `i` to `j` and from `i` to `k` point the same way, or exactly opposite ways. Comparing slopes would divide by zero on a vertical line. So multiply across instead: `(x2 - x1) * (y - y1) == (y2 - y1) * (x - x1)`.

Store every point that passes. Storing only `i` and `j` returns 2 for the three points of `diagonal-trap`, where one line is enough. Don't run this check with `j` equal to `i`: both sides are then 0, so every point passes. A line for one point alone is stored as just that point.

### Why nothing is missed

Take any best answer and draw its lines in our order: each time, the one that covers the first missing point. We try that line at every set on the way, so we reach the full set with no more lines than the best answer.

A new line always adds the missing point, so it always leads to a larger number. Going through the numbers in increasing order, each count is final before we extend it.

### Cost

Finding the points on every line takes O(n³) time. Then there are at most `2^n` sets, and each tries `n` lines, so the time is O(2^n · n). For 10 points that is about 10,000 steps. The list of counts takes O(2^n) space.
