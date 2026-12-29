## Score every pair

One pair is easy to score. The hard part is that a long list holds billions of pairs.

Start with the direct way. Drop the repeats first, because only different values count. Then take every ordered pair `(a, b)`, count the 1 bits of `a | b` and of `a & b`, and add the two counts. We call that sum the pair's score. The pair is excellent when its score reaches `k`.

The picture below does this for the first example, where `k` is 3. The grid on the right has a cell for every ordered pair.

<figure data-figure="every-pair"></figure>

Five pairs reach 3. The method is correct, because no pair is skipped. But 100,000 different values make 10 billion pairs. That is O(n²) time, with O(n) space for the different values. It is too slow.

Look at the finished grid again. The rows for 1 and 2 are identical. Something simpler than the values themselves decides the score.

## Count distinct values by their 1 bits

Take the pair 6 and 2, and read their binary digits one column at a time. The picture below compares the ones in the two values with the ones in their OR and AND.

<figure data-figure="columns"></figure>

A 1 in both values shows up in the OR and again in the AND. A 1 in only one value shows up in the OR alone. So no 1 is lost, and none is added. A pair's score is the number of ones in `a` plus the number of ones in `b`.

That is why the rows for 1 and 2 matched: each value has a single 1. Values with the same number of ones always behave the same, so we can put them in one group. Group 1 holds the values with a single 1, group 2 those with two, and so on. We only need each group's size.

<figure data-figure="build-groups"></figure>

Now pair the groups instead of the values. Take `a` from one group and `b` from another. Every such pair has the same score, the two group numbers added together. If it reaches `k`, all of those pairs count, and there are as many as the two sizes multiplied. If not, none of them do.

The picture below fills the same grid as before, a block at a time. Watch the first step rule out four pairs with one sum.

<figure data-figure="pair-groups"></figure>

Scoring every pair took nine steps. The groups take four and reach the same total, 5.

### Why the count is right

Each different value sits in exactly one group. So each ordered pair of values belongs to exactly one ordered pair of groups, and it is counted once or ruled out once.

Pairing a group with itself needs no special case. A group of 2 values gives 2 × 2 = 4 ordered pairs, and those include each value paired with itself.

The repeats must go before the groups are counted. On `nums = [4, 4, 4]` with `k = 2`, counting every copy gives a group of 3 and an answer of 9. There is only one value, so the answer is 1.

### Cost

Removing repeats and counting ones takes one pass over the list. A value up to 10⁹ has at most 29 ones, so there are at most 29 groups and 29 × 29 pairs of groups. That number doesn't grow with the list, so the time is O(n). The set of different values takes O(n) space.

The total can reach 10 billion, which is too big for a 32-bit integer. Use a 64-bit one.
