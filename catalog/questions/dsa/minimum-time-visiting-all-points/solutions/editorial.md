## Walk one second at a time

Two points can sit far apart, and there are many ways to walk between them. We need the time of the fastest one.

Call the walk from one point to the next a leg. A leg has two gaps to close: one in x and one in y. The simplest plan is to act it out. Each second, move one unit in x if x is still off, and one unit in y if y is still off. When both are off, that is a single diagonal step.

The picture below walks from `[0, 0]` to `[3, 4]`. Watch the two rows of cells. Each blank cell is one unit to close. While both rows have blanks, one second fills a cell in each.

<figure data-figure="one-leg"></figure>

The gaps hold 3 + 4 = 7 units, but the walk takes 4 seconds. The three units of x were closed on the way.

This gives the right answer for every leg. But it takes one pass of the loop for every second walked. If the longest leg takes `d` seconds, that is O(n × d) time. Each leg can be 2,000 units long, and we would count them one by one. It keeps only the position, the gaps and a count, so the space is O(1).

## Add the larger gap of each leg

Look at the rows again. The walk ended when the longer row was full. The shorter row never added a second.

So a leg takes as many seconds as the larger of its two gaps. We can read that number from the two points, with no walking.

The picture below does this for the third example. Each step counts one leg's two gaps as cells. The green number in the table is the gap that sets the time.

<figure data-figure="every-leg"></figure>

The three legs take 6, 2 and 5 seconds, for a total of 13. This larger-gap distance is called the Chebyshev distance.

### Why it's correct

No walk can be faster, because one second closes at most one unit of the larger gap. And a walk that fast exists: go diagonally until the smaller gap closes, then go straight.

The legs add up because each one starts exactly where the last one ended. Passing over a later point early saves nothing, since it doesn't count as a visit.

### Traps

- **Adding the two gaps.** From `[0, 0]` to `[3, 4]` that gives 7, but the answer is 4.
- **Measuring only from the first point to the last.** On `[[0, 0], [10, 0], [0, 0]]` that gives 0. The walk goes out and back, so the answer is 20.
- **Forgetting the absolute value.** A leg that goes left or down has a negative difference, but its gap is still positive.

### Cost

Each leg takes two subtractions and one comparison, however long it is. There are `n - 1` legs, so this is O(n) time. Only a running total is kept, so it is O(1) space.
