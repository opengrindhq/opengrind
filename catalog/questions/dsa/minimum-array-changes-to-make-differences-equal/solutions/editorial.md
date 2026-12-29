## Try every target gap

All the pairs must end with one common gap, but we don't know which. So try every gap `X` from 0 to `k`, and work out what each pair would cost.

One change keeps one value of a pair and moves the other. Keep the high value, and the other can drop as far as 0. That makes any gap from 0 to `high`. Keep the low value, and the other can rise as far as `k`. That makes any gap from 0 to `k - low`.

The wider of the two, `max(high, k - low)`, is the pair's reach. The picture below works it out for each pair of the fourth example. The number of blue cells in a row is the widest gap that choice can make.

<figure data-figure="one-change"></figure>

So for a target `X`, a pair has three possible costs:

- 0 if its gap is `X` already.
- 1 if `X` is within its reach.
- 2 if `X` is beyond its reach. Moving both values can make any gap: put one at 0 and the other at `X`.

The picture below tries every target. Each step fills one column with the four costs and adds them up.

<figure data-figure="every-gap"></figure>

Watch gap 5. Two pairs have it already, as many as have gap 1. But the pair 3 and 4 can't reach 5 with one change, so it costs 2. Gap 1 is cheaper. How common a gap is doesn't settle it.

This checks every pair for every target. With 100,000 numbers and `k` at 100,000, that is 5 billion checks. It is O(n × k) time and O(n) space, which is too slow.

## Count how many pairs each target gap can use

Look along one row of that grid. A pair's cost is 1 from gap 0 up to its reach, and 2 after it. Only its own gap breaks the pattern, with a 0.

So two numbers describe the whole row: the reach and the gap. We don't need to write the cells in between. Add 1 to `reach_count` at the pair's reach, and 1 to `gap_count` at its gap.

The picture below does this for each pair. The coloured stretch is every gap one change can make. Only two of its cells are counted: its end, and the pair's own gap in green.

<figure data-figure="count-ends"></figure>

Now visit the targets from `k` down to 0. A stretch that covers `X + 1` covers `X` too, so the pairs we have counted stay counted. The only new ones are those whose stretch ends at `X`, and `reach_count[X]` holds them. Keep the running total in `reachable`.

The cost at `X` follows from two kinds of saving. Start by charging every pair 2. Each pair that can reach `X` saves 1. Each pair already at `X` saves 1 more.

`cost = 2 * pairs - reachable - gap_count[X]`

The picture below makes this sweep. Each target reads just two boxes, however many pairs there are.

<figure data-figure="sweep"></figure>

The costs match the totals from the first approach, and the lowest is 2, at gap 1.

### Why nothing is missed

The sweep prices every target from 0 to `k`, so the best one is among them. A pair's own gap is never wider than its reach. So a pair already at `X` is always inside `reachable`, and it saves exactly 2.

The trap is to charge 1 to every pair that isn't at the target yet. On `nums = [0, 2, 0, 3, 2, 3]` with `k = 4`, two pairs have gap 3, so that gives 1. But the middle pair is 2 and 2, and one change can only make a gap up to 2. The answer is 2.

### Cost

Counting the pairs takes one pass over the array, and the sweep takes one step for each gap. That is O(n + k) time. The two arrays of counts take O(k) space.

Counting something once at the end of its stretch, then adding the counts up in one walk, is known as a prefix sum over counts. Here we walk from the high end, so it is a suffix sum.
