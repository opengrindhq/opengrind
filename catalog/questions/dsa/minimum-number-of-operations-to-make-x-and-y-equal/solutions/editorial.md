## Search every reachable value

Only a division makes real progress. The hard part is that you may have to step away from `y` to set one up.

A tempting rule is to divide whenever the value allows it, and step down otherwise. The picture below tries it on `x = 21`, `y = 1`.

<figure data-figure="never-up"></figure>

It takes 5 operations. Stepping up to 22 first takes only 3: 22, then 2, then 1. The rule can fail the other way too. From 5 to 4 it divides, though one step down was enough.

So we can't pick an operation by looking at the value alone. The simplest safe way is to try them all, in order of cost. Every value one operation away comes first, then every value two away. This is breadth-first search. The first time `y` comes up, no cheaper route can exist.

The picture below goes from 22 to 3. Watch how many boxes fill on the way to an answer of 2.

<figure data-figure="every-value"></figure>

This is correct, but it spreads one step at a time in both directions. It may visit every value up to `max(x, y) + 10`, so it takes O(max(x, y)) time and space. Most of those values are on no good route.

## Try the multiples next to the value

Two facts leave very little to try.

First, dividing never raises the value. So once the value is at or below `y`, only adding 1 helps, and the answer is `y - value`.

Second, above `y`, only the nearest multiples are worth dividing at. The picture below goes from 21 to 3 in two ways.

<figure data-figure="nearest"></figure>

Five steps before dividing by 5 do the work of one step after it. For 11, eleven steps do. So if you plan to divide, walk to the first multiple below or the first one above, and no further.

That leaves at most five ways to go on from a value above `y`:

- Walk straight down to `y`.
- Divide by 11, at the multiple just below or just above.
- Divide by 5, at the multiple just below or just above.

A division costs the steps to the multiple, plus one, plus the fewest operations from where it lands. That last part is the same question for a smaller value. So the function calls itself, and keeps the cheapest way.

The picture below runs this from 21 to 1. The purple value is being solved, and the blue one is where the division lands. Watch for the orange 2 near the end, which was solved before.

<figure data-figure="four-ways"></figure>

The orange 2 has nothing under it, because its answer was kept the first time. Keeping answers like this is called memoization. It is safe because the fewest operations from 2 don't depend on how we got there.

### Why nothing is missed

Take any best route from a value above `y`. If it never divides, it is the straight walk, which we count. If it divides, its first division is at a nearest multiple, because a farther one costs more. We try all of those.

The multiple above matters as much as the one below. From 9 to 2, the best route steps up to 10 and divides by 5, for 2 operations. Trying only the multiple below gives 6.

### Cost

Every value we reach is `x` divided by some 11s and 5s, rounded down, or at most two higher. There are O(log x) choices for how many 11s and how many 5s, so O(log² x) different values. From 10,000 down to 1, that is only 23 values. From 10,000 to 5,000 it is a single one, where the search above visits about 8,000.

Each value is solved once with constant work. So this takes O(log² x) time and O(log² x) space. The calls go only O(log x) deep.
