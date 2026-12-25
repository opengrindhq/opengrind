## Try every set of crimes

A set of crimes has to pass two tests at once: few enough members, and enough profit. A crime that earns well may need too many people.

The simplest way is to try them all. For each set, add up its members and its profit. Count it if the members fit in `n` and the profit reaches `min_profit`.

The picture below does this for three crimes, with 3 members and a target of 3. Each set goes in a box: the row is the members it needs, the column is the profit it earns. Watch for two sets that land on the same box.

<figure data-figure="every-set"></figure>

No set is skipped, so the count is right. But each crime doubles the number of sets. For `k` crimes this takes O(2^k · k) time and O(k) space. With 100 crimes it would never finish.

## Count sets by members used and capped profit

Look at the orange box. Crime 0 alone and crime 1 alone have the same two totals. A later crime changes both sets in the same way.

So we don't need to know which crimes are in a set. We only need to know how many sets have each pair of totals.

Let `ways[j][k]` be the number of sets that need at most `j` members and earn at least `k`. The answer will be `ways[n][min_profit]`. Columns stop at `min_profit`, because a set that earns more is no better than one that just reaches it.

Now add the crimes one at a time. For a crime that needs `g` and earns `p`, each set in a box is one of two kinds:

- **It leaves the crime out.** The old count, `ways[j][k]`, has these.
- **It takes the crime.** The rest of the set has `j - g` members, and must earn `k - p` more. If `k - p` is below 0, nothing more is needed, so read column 0.

A set can't be both kinds, so add the two counts:

`ways[j][k] = ways[j][k] + ways[j - g][max(0, k - p)]`

The picture below fills one row at a step. Taking the crime reads the orange row and moves it right by the profit. Watch the last box of the strip at the bottom, where the target is reached.

<figure data-figure="counts"></figure>

This is the 0/1 knapsack, where each item is used once or not at all, counting sets instead of picking the best one. Building answers from smaller saved ones is called dynamic programming.

### Why the rows go from many members to few

Row `j` reads row `j - g`, which must not have this crime in it yet. Going down from `n`, that row is still unchanged. The next picture goes up instead, with one crime and room for two.

<figure data-figure="twice"></figure>

The second row read counts that already had the crime in them. It returns 2, and the answer is 1.

### Why it's correct

Before the first crime, the only set is the empty one. It needs nobody and earns 0, so column 0 starts at 1 and the rest at 0.

Each new crime splits the sets into those without it and those with it. Both counts come from before the crime, so they are already right. No set is missed, and none is counted twice.

The profit must be "at least", not "exactly". Counting only sets that earn exactly the target fails on crimes that earn 2 and 3 with a target of 3. The pair earns 5 and counts too.

### Cost

For `c` crimes there are at most `n` rows to fill, with `min_profit + 1` boxes in each. Each box is one addition. That is O(c · n · min_profit) time, about a million additions at the limits. The grid takes O(n · min_profit) space.
