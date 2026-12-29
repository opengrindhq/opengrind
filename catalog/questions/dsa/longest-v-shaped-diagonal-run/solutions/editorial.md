## Walk every turn

A run can turn on any of its cells, and you can't tell early which turn pays off. Going straight for as long as possible may skip the turn that opens a long second leg.

The simplest way is to try every turn. Start from each `1` and walk the first leg in each of the four directions. Then stand on each cell of that leg, turn clockwise, and walk the second leg. Add the two lengths and keep the largest sum.

The picture below does this on the first example. Blue is the first leg and orange is the second.

<figure data-figure="every-turn"></figure>

It is correct, because a run is fixed by its start, its first direction and the cell it turns on. A turn on the `1` itself gives a straight run, so those are covered too.

But the same cells are walked again and again. The `0` in the bottom-left corner ends the second leg of two different runs. On a large grid this adds up. Take 500 rows and 500 columns, with a top row of `1`s and then rows of `2`s and `0`s in turn. The second legs alone pass about 42 million cells.

Each direction has at most one first leg through a cell, so there are at most `4 × n × m` turns to try. Each second leg has up to `min(n, m)` cells. That is O(n · m · min(n, m)) time. The two legs take O(min(n, m)) space.

## Measure each leg from both sides of its corner

A second leg doesn't care how the run reached its corner. After a `1` or a `0` comes a `2`, and after a `2` comes a `0`. **The value you stand on says what must come next**, so a leg's length can be counted once and used by every run that turns on to it.

We keep two counts for each cell and each direction. The first is how long a run is when it arrives at the cell. A `1` starts at 1. Any other cell takes the count of the cell behind it plus one, if a run arrives there and the pattern goes on. Otherwise it is 0.

The cell behind must be ready first. So the two downward directions go from the top row, and the two upward ones from the bottom row.

<figure data-figure="arriving"></figure>

The second count is how long a leg is when it leaves the cell, with that cell included. This one is built from the cell ahead, so the rows go the other way round. Every cell has at least 1, because a leg may start from any value.

<figure data-figure="leaving"></figure>

Now take each cell as the corner. Add the run that arrives there to the leg that starts at the next cell, one turn clockwise. Watch the first step of the picture below: 3 cells arrive and 2 more leave, which gives 5.

<figure data-figure="joining"></figure>

Saving counts in a table and building each one from its neighbour is called dynamic programming.

### Why nothing is missed

Every run has one corner, and its two legs are exactly the two counts read there. A straight run turns on its own `1`. Both counts are the longest possible, so their sum is the longest run through that corner.

Two slips break this. Adding the leaving count of the corner itself counts that cell twice: on the single row `1 2 0` it returns 2, but the answer is 1. Turning the wrong way breaks the rule: on the rows `1 0`, `2 2` and `2 1` it returns 2, but the answer is 3.

### Cost

There are four directions, and each one visits every cell a fixed number of times. That is O(n · m) time. The two counts take eight numbers for each cell, so it is O(n · m) space.
