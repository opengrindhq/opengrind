One pair is easy: put the smaller of its two letters first. The hard part is that pairs share positions. A letter can travel through a chain of trades, so no pair can be settled on its own.

## Explore every reachable string

Start with `s` and use each pair on it once. Every new string that gives is reachable too, so use the pairs on it as well. Keep a set of the strings already seen, so none is tried twice. When nothing is left to try, the smallest one seen is the answer.

The picture below runs this on `acb` with the pairs 0–1 and 0–2. Watch how many strings turn up, and where the smallest one appears.

<figure data-figure="every-string"></figure>

It's correct, because it tries everything. The count is the problem. Three linked positions with different letters already give six strings, which is every order of the letters. Ten give 3,628,800.

If `R` strings are reachable, `m` is the number of pairs and `n` the length, each string makes `m` trades that copy `n` letters. That is O(R × m × n) time and O(R × n) space.

## Group the positions, then sort each group

A tempting shortcut is to trade only when the smaller letter moves forward, and stop when no pair helps. Here it is on the same string.

<figure data-figure="stuck"></figure>

It stops at once, yet `abc` was in the list above. Getting there takes trades that look worse first. So looking at one pair at a time can't work.

Look at all six strings again. No pair joins positions 1 and 2, but chained trades still reached every order. **Positions linked by pairs, directly or through others, can hold their letters in any order.** The smallest order is the sorted one. So we need only the groups, never the trades.

First, find the groups. Each position keeps a parent, and following parents leads to its group's root. For each pair, find both roots. If they differ, point one root at the other, and the two groups become one. This is union-find. The picture runs it on `dfbeca`.

<figure data-figure="join"></figure>

Then go through the positions from left to right and collect each one under its root. For each group, sort its letters and put them back into its positions, smallest letter first.

<figure data-figure="refill"></figure>

### Why it's correct

Letters never leave their group, since no pair crosses between groups. So each group can be solved alone.

Inside a group, any order can be reached. Pick a position whose removal leaves the others linked; there always is one. Carry the letter it should hold to it, one trade at a time, then leave that position alone. The rest are still linked, so repeat until every position is settled.

Sorted is best because the earliest position that differs decides which string is smaller. The group's smallest letter belongs in its earliest position, then the next smallest, and so on.

One near-miss joins the two ends of a pair and not their roots. In `hub-trap`, position 0 first gets parent 1, then the second pair changes it to 2. Position 1 is cut off, and the result stays `acb`.

### Cost

Each find points the positions it passes nearer the root, so walks stay short: O(log n) each on average. With `n` positions and `m` pairs, the groups cost O((n + m) log n). Sorting all the groups costs O(n log n) at most. Together that is O((n + m) log n) time.

The parents, the groups and the answer each hold `n` entries, so it is O(n) space.
