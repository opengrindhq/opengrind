## Best score for each prefix, one more group each round

A big number does best alone, where no small neighbour pulls its average down. But the groups are runs of neighbours, and there are only `k` of them. Giving one number its own group decides what the others can do.

We could try every cut. For 100 numbers and 50 groups there are about 5 × 10^28 of them, far too many. Two facts bring that down.

### Use every group you are allowed

Splitting a group in two never lowers the score. The picture below levels a group out at its average, then splits it. Watch the total: levelling never changes it.

<figure data-figure="split"></figure>

The two sides can't both average less than the whole, or their total would be smaller. So the higher side alone already matches the group it came from. The other side's average is above zero, because every number is at least 1, so it only adds to the score.

So a cut into fewer than `k` groups can always be split again for a better score. We only need to look at cuts into exactly `k` groups.

### Decide the last group only

Every cut ends with a last group. If it starts at position `j`, the numbers before it are the first `j` numbers, cut into one group fewer. The last group's average doesn't depend on how those are cut. So only their best score matters, and we can work that out once and keep it.

That gives the rule for the first `i` numbers in some number of groups. Try every start `j` for the last group. Add the best score of the first `j` numbers, with one group fewer, to the average of the last group. Keep the largest sum.

With one group, the score is the plain average. Each round after that allows one more group and reads only the round before.

The picture below runs `nums = [2, 9, 1, 8]` with `k = 3`. Orange is the part already scored, and blue is the last group. Watch the last two steps. The 8 looks like it should stand alone, but sharing its group with the 1 lets the 9 stand alone instead.

<figure data-figure="last-group"></figure>

Saving best scores for the start of the list, then building longer ones from them, is called dynamic programming.

### Why nothing is missed

Take any cut of the first `i` numbers. Its last group starts somewhere, and we tried that start. The part before it can't score more than the best we saved for it. So no cut beats the number we keep.

Each round must read the round before, not its own row. If a round reads its own row, it can use more groups than it is allowed. On `example-1` that mistake makes three groups, not two, and returns 12; the answer is 9.5.

Divide as decimals, too. Whole-number division drops the fractions, and `example-1` then returns 9.

### Cost

The average of a run needs its sum. Prefix sums, the running totals from the start of the list, give any run's sum with one subtraction.

There are up to `k` rounds. Each has up to `n` ends, and each end tries up to `n` starts. That is O(k · n²) time. Only two rows of scores and the prefix sums are kept, so the space is O(n).
