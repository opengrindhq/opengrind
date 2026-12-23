## Try every split

The two splits we want can look nothing alike, and one cut changes the cost of two pieces at once. So it is hard to say where to cut first.

The simplest way is to try them all. Making `k` pieces takes `k - 1` cuts, and there are `n - 1` places to cut. Choose the places in every possible way, score each split, and keep the highest and lowest scores.

The picture below does this on the first example. Four places and two cuts give six splits. A piece costs its first weight plus its last, so green marks the weights that count.

<figure data-figure="every-split"></figure>

It is correct, because every valid split is one of these choices. But the number of choices, written C(n - 1, k - 1), grows very fast. Just 40 marbles in 20 pieces give about 69 billion splits.

Scoring one split takes O(k), so the time is O(C(n - 1, k - 1) × k). The space is O(k), for the cuts being tried.

## Rank the cut costs and take the extremes

Look at what stayed green in every split above. The first marble always starts a piece, and the last marble always ends one. Those two weights are in every score.

Everything else in the score comes from the cuts. A cut between two marbles ends one piece on the left marble and starts the next on the right one. So it adds the sum of those two weights.

The picture below prices every cut in the fourth example.

<figure data-figure="price-of-a-cut"></figure>

Here is the insight: a cut adds the same amount wherever the other cuts go. So a score is a fixed part, the first weight plus the last, and then one cost for each cut.

That makes both extremes easy. Any `k - 1` places make a valid split. The highest score uses the `k - 1` largest cut costs, and the lowest score uses the `k - 1` smallest. The fixed part is in both, so it cancels when we subtract.

So sort the costs and take from both ends. In the picture below, watch the bottom rows. They show that each set of cuts is a real split of the row.

<figure data-figure="two-extremes"></figure>

### Why it is correct

Take any other choice of `k - 1` cuts. It swaps some of the largest costs for others that are no larger, so its score is no higher. The same swap, turned round, shows no choice scores lower than the smallest costs. This is called an exchange argument.

When `k` is large, the same cut can be in both sets. That is fine, because they are two separate splits. With one piece there are no cuts, so the gap is 0.

Two near misses are common:

- **Taking `k` costs.** There are only `k - 1` cuts. On `[1, 1, 10, 1, 1]` with `k = 2`, taking two from each end gives 18, but the answer is 9.
- **Pricing a cut by the difference of its marbles.** Both weights are added to the score, so the price is their sum. On `[1, 6, 2, 9]` with `k = 2`, differences give 3, but the answer is 4.

### Cost

One pass prices the cuts, and sorting them takes O(n log n) time. The costs and their sorted copy take O(n) space. The sums can reach about 2 × 10^14, so they need a 64-bit integer.
