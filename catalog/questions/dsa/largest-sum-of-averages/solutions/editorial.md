## Best score for each prefix, one more group each round

Cutting the list into groups is a choice about where each group ends. Start with the best score for each prefix when it is one group: the average of the first `i` elements.

Now allow one more group. The best cut of the first `i` elements into `g` groups ends with a last group that starts at some position `j`. Everything before that last group is a prefix cut into `g - 1` groups, and its best score is already known. So the score is the best of `best[j] + average(j..i)` over all valid `j`, where `best` is the table from the previous round. Repeat for each number of groups up to `k`.

Averages come from prefix sums, so `average(j..i)` is one subtraction and one division. Splitting a group never lowers the sum of averages, so using exactly `k` groups gives the largest score.

On the first example, `nums = [4, 1, 7]` with `k = 2`:

| Last group starts at | Best for the part before | Last group average | Score |
|---|---|---|---|
| 1 (`[1, 7]`) | 4 | 4 | 8 |
| 2 (`[7]`) | 2.5 (from `[4, 1]`) | 7 | 9.5 |

The best is 9.5.

There are `k` rounds, and each round tries up to `n` starts for each of up to `n` ends, so the time is O(k × n²). The space is O(n) for two rows of the table.
