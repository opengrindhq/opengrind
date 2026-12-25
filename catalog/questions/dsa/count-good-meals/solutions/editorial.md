## Check every pair

A good meal adds up to 1, or 2, or 4, or 8, or any later power of two. There is no single target, so it isn't clear what partner a dish should look for.

The simplest way is to try every pair. Add the two scores and ask whether the sum is a power of two.

There is a quick test for that. A power of two has exactly one 1 in binary: 8 is `1000`, while 12 is `1100`. Taking `s & (s - 1)` clears the lowest 1, so it leaves 0 only when there was one 1 or none. The sum 0 has none, so also check that `s > 0`.

The picture below walks the first example, `[2, 6, 6, 10]`. The grid has a cell for every pair: the row is the earlier dish, the column the later one. Each step fills one cell.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 dishes make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many pairs at once.

## Look up the partners seen so far

Turn the question round. Don't ask whether a sum is a power of two. Pick the power first, then ask what the partner must score.

Take the 10. To make 16, its partner must score 16 − 10 = 6. To make 32, it must score 22. Each power allows exactly one partner score.

There are few powers to try. Scores go up to 2^20, so no sum is above 2^21. That leaves 22 powers, from 1 to 2^21. So each dish has at most 22 useful partner scores, however long the list is.

Now walk the list once, and keep a table from each score to the number of earlier dishes that have it. For each dish:

1. Work out the partner score for each power: the power minus this score.
2. Look up each partner score in the table, and add up the counts.
3. Add that to the answer.
4. Count this dish in the table.

The picture below runs this on the same list. A dish asks for its partners, and the answers settle its whole column in the grid. Some partner scores are negative; no dish has one, so their count is 0. Watch the last step: the 10 asks for a 6 once and finds two meals.

<figure data-figure="partners"></figure>

A table that finds a value by its key like this is called a hash map.

### Why the count is right

Every pair has an earlier dish and a later one. When the later one asks, the earlier one is already in the table. A pair has one sum, so at most one power finds it. Each good meal is counted exactly once.

Three details decide whether the code is right:

- **Keep a count, not a yes or no.** On `[2, 2, 2]`, the third dish has two partners. A set of scores finds only one, and returns 2 instead of 3.
- **Look up first, then count the dish.** On `[2, 2]`, a dish counted too early would pair with itself, since 2 + 2 = 4.
- **Go up to 2^21.** Two dishes at the top score, 1,048,576, add up to exactly that.

### Cost

Each dish costs 22 lookups and one update, and each takes constant time on average. The number of powers grows with the logarithm of the largest score, C. So this is O(n log C) time. The table holds at most one entry per dish, so it is O(n) space.

The count can reach almost 5 billion, which does not fit in 32 bits. Keep it in a 64-bit integer, and take the remainder by 10^9 + 7 at the end.
