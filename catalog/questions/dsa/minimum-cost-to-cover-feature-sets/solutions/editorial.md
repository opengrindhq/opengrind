## Try every group of models

The cheapest models may not be the ones you need. Take costs 1, 1 and 9, where the first two models have only A and the last has only B. The cheapest pair costs 2, but nobody in it has B. The best pair that has both features costs 10.

So start with a method that can't be fooled. Try every group. Add up its cost and combine its masks with OR. If the result is 3, compare the total with the best for a group of that size.

The picture below does this for those three models. Tinted models are the group being tried.

<figure data-figure="groups"></figure>

No group is skipped, so the answer is right. But each new model doubles the number of groups. That is O(2^n · n) time and O(n) space, and with 500 models it would never finish.

## Count and feature table

Look at the two cheap models again. Both cost 1 and both have only A. The third model could join either one, and the result was the same.

That holds for any two groups of the same size with the same features. Whatever joins later adds the same cost and the same features to both. So the cheaper group stays ahead, and the dearer one can be forgotten.

There are only four sets of features: none, A, B, and both. So we need one total for each group size and each of those four sets. Call it `dp[j][m]`, the cheapest total of `j` models whose masks combine to `m`.

It starts with only the empty group: 0 models, no features, cost 0. Then add the models one at a time. A model can join the group in any filled box:

- the group grows by one, so `j` becomes `j + 1`
- its features become `m | features[i]`
- its total grows by `cost[i]`

If the new total is smaller than the one in that box, it replaces it. Otherwise the box stays as it is.

The picture below runs this on the fourth example. Orange is the box being read, and purple is the box offered a new total. Watch the box for 2 models with only A: 6 goes in, and 3 replaces it.

<figure data-figure="boxes"></figure>

Building answers from smaller saved answers is called dynamic programming. Here one side of the table is a mask, so it is often called bitmask DP.

### Each model only once

Each model starts at the largest group and moves to smaller ones. The order matters. Going the other way, a model changes a row and then reads that row, so it joins itself. The picture below shows that mistake on two models that cost 5 and 1.

<figure data-figure="upward"></figure>

The code returns 2 for two models, and the right answer is 6. Going down on `j`, the row being read hasn't been changed by this model yet.

### Why it's correct

Every group is either without the new model, and already counted, or it is a smaller group plus the new model. Both cases are tried. Only a group that a cheaper twin can replace is ever dropped. So after the last model, `dp[k][3]` is the cheapest group of `k` with both features. If that box is still empty, the answer is -1.

Keep the models with no features too. They add nothing but cost, yet a pick of exactly `k` models may need one to reach its size.

### Cost

For each of `n` models we visit at most `n` group sizes, with four boxes each. That is O(n²) time, about half a million visits for 500 models. The table has four boxes for each size, so it is O(n) space.
