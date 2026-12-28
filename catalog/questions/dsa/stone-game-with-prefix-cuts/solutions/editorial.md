## Try every cut

A turn earns its sum, but it also decides which turns are left for the other player. So the largest sum isn't always the best one. The picture below plays that tempting rule for both players on the row 1, -5, 4, -8, 3. The best result there is Ada 3 ahead.

<figure data-figure="largest-sum"></figure>

The picture also shows something useful. The row keeps changing, but the leftmost stone never holds anything new. It is the sum of the original stones from the first one up to some place. We call that place the **cut**.

So a cut at stone `k` scores the sum of stones 0 to `k`, however the game got there. Those sums are **prefix sums**, and one pass works them all out. The first cut is at stone 1 or later, because a turn takes at least two stones.

Next, one number says how a game ends. The **lead** is how far ahead the player to move finishes. After our cut, the other player moves, and their lead counts against us. So a cut is worth its sum minus their lead from that cut.

The lead from a place depends only on cuts further right. So start at the right and try every cut from every place. The picture below does that on the same row. Watch the columns of the grid.

<figure data-figure="every-cut"></figure>

It is correct, because each lead keeps the best of all the cuts allowed. But it compares every place with every later cut, so the time is O(n²). A row of 100,000 stones makes about 5 billion comparisons. The sums and the leads take O(n) space.

## Keep one running best from the right

Each column of that grid holds one number, repeated. So moving one place left adds just one new cut to compare, the nearest one. The best of all the others is already known.

The new cut needs a lead to subtract, and that is the same number. Say we are looking at a cut at stone `k`:

- **Skip it.** We choose from the cuts after `k`, so our lead is the best of those.
- **Make it.** The other player chooses from the cuts after `k`, so that best is their lead.

One number does both jobs. The whole step is `best = max(best, prefix[k] - best)`. The picture below runs it on the same row. The blue pair is the best so far, handed to the other player.

<figure data-figure="running-best"></figure>

Three steps replace the ten cells of the grid. Building the answer from small pieces already solved is called **dynamic programming**. Here it needs only one saved piece.

### Why it is correct

The best starts at the total, because the last cut takes every stone and leaves no reply. After each step, it is the lead of a player who may cut at `k` or anywhere later. At stone 1 those are all of Ada's first turns, so the best is the answer.

Three slips are easy to make:

- Adding the best counts the other player's lead as our own. On `[5, -3, -4]` that gives 0, but the answer is 4.
- Starting the best at zero fails when every cut loses points. On `[-4, -4]` the only turn scores -8.
- Walking on to stone 0 allows a turn of one stone. On `[9, -10]` that gives 10, but the answer is -1.

### Cost

One pass builds the sums and one walks back, so the time is O(n). The list of sums takes O(n) space. The walk could instead start from the total and subtract one stone at a time, which brings the extra space down to O(1).
