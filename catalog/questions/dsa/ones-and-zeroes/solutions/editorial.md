## Try every group of strings

A string that looks cheap can be a bad pick. It may use up a budget that two other strings would have shared.

Take the strings 00, 01 and 10, with 2 zeros and 2 ones to spend. They are equally long, so taking the shortest first starts with 00. It spends both zeros, so nothing else fits, and the count is 1. The other two fit together, for a count of 2.

So start with the method that can't be fooled. Go through the strings in order, and follow both choices for each: skip it, or take it if both budgets can still pay. The picture below grows one path at a time. Watch for the two orange boxes near the end.

<figure data-figure="groups"></figure>

Every group that fits has its own path, so none is missed. But each string can double the number of paths. For `L` strings of up to `s` digits, that is O(2^L · s) time. The calls go one level deep for each string, so the space is O(L). With 600 strings it would never finish.

## Keep the best count for every pair of budgets

Look at the orange boxes again. One group took 10 and the other took 01. Both hold one string, with one zero and one one left. From there on, they are the same.

So we don't need to know which strings were picked. We need one number for each pair of budgets: the most strings that fit. Call it `best[z][o]`, for `z` zeros and `o` ones.

Now add the strings one at a time. For each pair of budgets, a new string has two cases:

- **Leave it out.** The count stays what it was for the same budgets.
- **Take it.** Pay its zeros from `z` and its ones from `o`. The count is one more than the best for the budgets left.

Keep the larger. A string must fit both limits, so a pair that is short on either one keeps its old count.

The picture below uses the same three strings, with a new grid after each one. The purple box is being filled. In the grid before it, blue is leaving the string out, and orange is what is left after paying. Watch how 00 reaches up two rows, while 01 reaches up one row and left one column.

<figure data-figure="table"></figure>

This is the 0/1 knapsack, where each item is used zero times or once, with two limits instead of one. One limit needs a row of answers, and two limits need a grid. Building answers from smaller saved ones is called dynamic programming.

### One grid is enough

Each grid reads only the one before it. So keep a single grid and write over it in place:

`best[z][o] = max(best[z][o], best[z - zeros][o - ones] + 1)`

Now the order matters. The next picture has one 01, and budgets with room for two. It visits the small budgets first.

<figure data-figure="up"></figure>

The last box read a count that already had the 01 in it. Visit the large budgets first instead. Each box reads one that hasn't changed yet.

<figure data-figure="down"></figure>

Both loops must go down. A string of only ones costs no zeros, so it reads a box in its own row. If the ones go up, that box has already changed. On the second example this mistake returns 5, and the answer is 3.

### Why it's correct

Before the first string, every count is 0, which is right. Each new string is either left out or taken, and each box tries both. The two numbers it reads are the best counts for the strings before. So the new count is the best too, and `best[m][n]` ends as the answer.

Keep the two limits apart. Adding them into one total lets 11 pass with a budget of one zero and one one. Its length fits the total of 2, but it needs two ones.

### Cost

Counting a string's digits takes O(s). Then it visits at most `m · n` boxes that can pay for it, with constant work in each, plus the edges of the grid. That is O(L · (s + m · n)) time, about 6 million visits at the limits. The grid takes O(m · n) space.
