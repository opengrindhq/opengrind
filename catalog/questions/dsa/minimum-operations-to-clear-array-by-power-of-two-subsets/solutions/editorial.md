## Best answer for every subset

A big group clears many numbers at once. But it can take a number that another one needs.

The tempting rule is to remove the biggest allowed group every time. The picture below runs it on `[1, 1, 1, 2, 3, 4, 7]`. Watch what the first group leaves behind.

<figure data-figure="biggest-first"></figure>

The rule gets stuck and answers -1, but three operations are enough. The 7 needed four of the numbers the first group took. So we can't judge a group by its size alone. We also need to know what it costs to clear the numbers it leaves.

### Which sets can go in one operation?

We will ask this about the same sets again and again, so work it out once for each. The squares of a set are the square of its first number, plus the squares of the rest. The rest is a smaller set, already added up.

The picture below does this for `[2, 0, 4]`. Watch the blue sum: it is one we already have.

<figure data-figure="group-sums"></figure>

There is a quick test for a power of 2. It has a single 1 in binary, and subtracting 1 turns that bit off. So `s & (s - 1)` is 0. For 16 that is `10000 & 01111`. For 20 it is `10100 & 10011`, which leaves a 1.

The test has a trap: it also passes for 0. A sum of 0 isn't a power of 2, so the code checks `s > 0` too. Without that, `zeros-only` returns 1, but the answer is -1.

### Try every split?

We could try every way to split the array into groups. For 12 numbers there are about 4.2 million ways, and many of them repeat the same work. After any first groups, the cost of the rest depends only on **which numbers are left**, not on how we got there. So keep one answer for each set of numbers: the fewest operations that clear it.

### Only groups with the first number

For one set, which groups do we have to try? Look at its first number. Some group has to take it. The order of the operations doesn't change how many there are, so let that group go first.

Each try costs one operation, plus the fewest for the numbers it leaves. The set keeps its lowest count. If no try works, the set can't be cleared.

The picture below has a column for each set and a row for each group. Watch the blue box: every try looks up an answer that is already there.

<figure data-figure="every-set"></figure>

The whole array gets four tries. Two groups add up to 20, so they aren't allowed. The other two both give 2.

### Storing a set as a number

Give each number in the array one bit, which is 1 while it is still here. A whole set then fits in one integer, called a bitmask. For `[2, 0, 4]`, the first bit is worth 1, the second 2 and the third 4. So the set of 2 and 4 is 1 + 4 = 5.

Three small steps do the work:

- `mask & -mask` gives the bit of the first number still here.
- `sub = (sub - 1) & rest` moves to the next smaller choice among the other numbers, down to none of them.
- `mask ^ group` gives the numbers left over.

Taking numbers out always makes the bitmask smaller. So we go from 1 upwards, and every leftover is worked out before it is needed. This is dynamic programming over subsets, or bitmask DP.

### Why nothing is missed

Any way to clear a set puts its first number in exactly one group, and we try every group that holds it. The rest is a smaller set, whose fewest operations are already known. So the best split is always among the counts we compare.

### Cost

Each number is in one of three places: already gone, in the group, or left over. That bounds the tries by 3^n, so the time is O(3^n). Fixing the first number halves it: 12 numbers need 265,720 tries. We store a sum and a count for each set, so the space is O(2^n), or 4,096 sets.
