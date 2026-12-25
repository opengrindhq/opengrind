## Look up each value's opposite

The answer needs two values, `k` and `-k`, and they can sit anywhere in the list.

The simplest way is to scan. Take each positive value `x` and read the whole list, looking for `-x`. Keep the largest `x` that finds one. This is correct, but every scan settles only one value. With 1,000 values, that can take about a million comparisons. A computer still does that quickly, but a list 10 times longer takes about 100 times the work.

The scan is wasteful because we already know what we are looking for. The only opposite of 6 is -6. So the only question is whether -6 is in the list.

A hash set answers that. It stores values, and tells you in about one step whether it holds one. Put all of `nums` in the set. Then walk the list once, with `best` starting at -1:

1. Skip `x` if it is negative, since `k` must be positive.
2. Ask the set for the opposite of `x`.
3. If it is there and `x` is larger than `best`, set `best` to `x`.

The picture below walks the second example. The grid has a cell for every comparison the scans could make. Watch how one question settles a whole row.

<figure data-figure="lookup"></figure>

### Why it goes on after a match

The first match need not be the largest. On `[4, -4, -9, 9]`, the walk meets 4 before 9.

<figure data-figure="keep-largest"></figure>

The larger match can also come first, as in `[9, 6, 3, -3, -6, -9]`. Then 6 and 3 match too, but neither is larger than 9, so `best` stays.

### Why best starts at -1

It is tempting to start `best` at 0. On `[-5, 3, 7]` nothing matches, and the start value is what comes back.

<figure data-figure="zero-start"></figure>

Starting at -1 fixes this. It is the value to return when nothing matches, and every positive value is larger than it.

### Why nothing is missed

The set is full before the first question, so it doesn't matter whether `-k` comes before or after `k`. Every positive value asks for its only possible opposite. So every match is seen, and `best` keeps the largest.

Repeats do no harm. In `[7, 7, -7]`, the second 7 matches again but is not larger than `best`. No value can match itself, because the list has no 0.

### Cost

Filling the set takes one step for each value, and so does the walk. That is O(n) time on average. The set can hold every value, so it takes O(n) space. The scans need no extra space, so the set trades memory for time.
