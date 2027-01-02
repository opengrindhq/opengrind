## Try every total

All the pairs must end with one common total, but we don't know which. The values go from 1 to `limit`, so the total is somewhere from 2 to `2 * limit`. Try each one, and work out what every pair would cost.

One move keeps one value of a pair and sets the other to anything from 1 to `limit`. Call the smaller value `low` and the larger one `high`. Keep `low`, and the total can be as small as `low + 1`. Keep `high`, and the total can be as large as `high + limit`.

The picture below works this out for each pair of the fourth example. Watch the blue cells of the two choices. They always overlap, so together they make one unbroken stretch.

<figure data-figure="one-move"></figure>

So for a given total, a pair has three possible costs:

- 0 if it makes the total now.
- 1 if the total is between `low + 1` and `high + limit`.
- 2 if the total is outside that stretch. Changing both values can make any total from 2 to `2 * limit`.

The picture below tries every total. Each step fills one column with the four costs and adds them up.

<figure data-figure="every-total"></figure>

Watch total 9. Two pairs make it already, more than any other total. But the other two pairs are too small to reach 9 with one move, so they cost 2 each. Total 5 is cheaper, so picking the most common total is not enough.

This checks every pair for every total. With 100,000 values and `limit` at 100,000, that is about 10 billion checks. It is O(n × limit) time and O(n) space, which is too slow.

## Count one-move totals with a difference array

Look along one row of that grid. A pair costs 1 along its whole blue stretch and 2 outside it. Only its own total breaks the pattern, with a 0.

So three places describe the whole row: where the stretch starts, where it ends, and the pair's own total. We don't need to write the cells in between.

Keep two arrays indexed by total. In `gain`, add 1 at `low + 1`, where the pair joins. Take 1 away at `high + limit + 1`, just past the end, where it leaves. In `exact`, add 1 at the pair's own total.

The picture below writes these notes for each pair.

<figure data-figure="mark-ends"></figure>

Now visit the totals from 2 upward. Add `gain[total]` to a running count, `reachable`. It holds how many pairs can make this total with one move.

The cost follows from two kinds of saving. Start by charging every pair 2 moves. Each pair counted in `reachable` saves 1. Each pair already at the total saves 1 more.

`cost = 2 * pairs - reachable - exact[total]`

The picture below makes this walk. Each total reads just two boxes, however many pairs there are.

<figure data-figure="sweep"></figure>

The costs match the sums from the first approach, and the lowest is 3, at total 5.

Writing only the two ends of a range, then adding them up in one pass, is called a difference array. The running count is its prefix sum.

### Why nothing is missed

The walk prices every total from 2 to `2 * limit`, so the best one is among them. A pair's own total is always inside its stretch. So a pair already at the total is counted in `reachable` too, and it saves exactly 2.

Two slips break this. Leave out `exact`, and a finished pair is still charged a move: on `nums = [1, 1]` with `limit = 1` that gives 1, but the answer is 0. Take the pair away at `high + limit` and not one place later, and the last total of its stretch is lost. On six 7s with `limit = 7` that gives 3, and the answer is 0.

### Cost

Writing the notes takes one pass over the pairs, and the walk takes one step for each total. That is O(n + limit) time. The two arrays take O(limit) space.
