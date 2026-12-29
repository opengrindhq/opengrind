## Count colors by position parity

A row may use two colors, but we don't know which two, or where each one goes. The rows don't affect each other, so we solve each one alone and add the results.

The slow way is to try every pair of colors on a row. There are 26 × 25 = 650 ordered pairs. For each pair, walk the row and count the balls that don't match. With 2,000 rows of 50 balls, that is 65 million comparisons.

### Two groups that don't share

Look at a finished row instead. It has two colors, and no neighbors match, so the colors must take turns: `A B A B A`. The balls at even positions (0, 2, 4, …) all have one color. The balls at odd positions (1, 3, 5, …) all have the other.

So each row splits into two groups, and each group ends up in one color. A ball stays only if it already has its group's color. That means **we only need to know how often each color appears in each group.**

The picture below reads the first example ball by ball and fills those counts. Watch the lower row: both groups end up with the same color.

<figure data-figure="two-groups"></figure>

Two groups in the same color would put equal balls side by side. So the two groups must pick different colors.

### Pick the cheapest pair

Say the even group takes color `a` and the odd group takes color `b`. The even group keeps `even[a]` balls and the odd group keeps `odd[b]`. All other balls change. We try every pair with `a != b` and keep the cheapest. Each pair now costs one small sum, not a walk along the row.

The picture below does this for four rows. Watch the third row, where B leads both columns but only one group can have it.

<figure data-figure="pick-two"></figure>

### Why nothing is missed

Every row that follows the rules is one of these pairs, and we try them all. For a given pair, the cost is exact: a ball changes only when it doesn't have its group's color.

A row with one ball works too. The odd group is empty, so it costs nothing whatever color it picks.

### The traps

**Counting colors over the whole row.** It seems right to take the two most common colors and put the most common one first. The picture below runs that idea on the second example.

<figure data-figure="wrong-side"></figure>

K is the most common color, but most of the K balls sit at odd positions. A count over the whole row can't tell us that. The shortest test that catches this is `A B B`: this code returns 2, but the answer is 1.

**Letting both groups pick the same color.** On `B B B B` each group would keep all of its balls, for a cost of 0. But that row breaks the rules, and it needs 2 recolors.

**Trying only the colors in the row.** `B B B B` has one color, so there is no pair to try. The code tries all 26 letters, so a second color is always there.

### Cost

Reading a row of `m` balls takes `m` steps, and trying the pairs takes 26² steps. For `n` rows the time is O(n × (m + 26²)), about 1.5 million steps at the largest size. The counts are two lists of 26 numbers, so the space is O(26), which does not grow with the grid.
