## Dynamic programming by rounds and pigs

A pig that lives tells you something too, and it can drink again. So the hard part is counting how much a few pigs can find out when some of them may die on the way.

Look at one round. Call the two pigs A and B. Before they drink, put the buckets into four piles: nobody drinks from it, only A does, only B does, or both do. Afterwards, the pigs that died name the pile with the poison.

Now only that pile matters. The pigs still alive have one round fewer to search it. So a pile may be as big as those pigs can settle in the rounds left. To settle a number of buckets means to always find the poisoned one among them.

Let `dp[p][r]` be the most buckets that `p` pigs settle in `r` rounds. The picture below fills it for the second example, one round at a time. Watch where each pile's size comes from.

<figure data-figure="piles"></figure>

With more pigs, the piles where `k` pigs drink are all the same size. There are `comb(p, k)` of them, the number of ways to choose `k` pigs out of `p`. So `dp[p][r]` is the sum of `comb(p, k) × dp[p - k][r - 1]` over every `k` from 0 to `p`.

The answer is the first `p` whose last column reaches `buckets`. The code fills rows for up to 15 pigs. Even with one round, 10 pigs settle 1024 buckets, so 15 is always enough.

With `p` rows, each cell adds up to `p + 1` numbers. That is O(p² × rounds) time and O(p × rounds) space.

## Multiply by the fates of one more pig

Look at the last column of that table: 1, 3, 9. Each pig multiplies the count by 3. That is no accident, and it gives a much shorter answer.

Follow one pig through the whole test. With 2 rounds it can die in the first, die in the second, or live through both. Call that its fate. One pig has `rounds + 1` fates, because living is one of them.

So give each bucket its own pair of instructions: when A drinks from it, and when B does. The picture below lays nine buckets out that way and runs the test.

<figure data-figure="plan"></figure>

A bucket's instructions are also the fates it would cause. If the poison is in a bucket that A drinks from in round 2, then A dies in round 2. So the fates at the end point back to one bucket.

**Each pig multiplies the number of buckets we can tell apart by `rounds + 1`.** Start with no pigs and 1 bucket, and add pigs until the product reaches `buckets`. The picture below does this for the second example.

<figure data-figure="one-more-pig"></figure>

For three pigs or more, each bucket gets one instruction for each pig. That is the bucket's number written in base `rounds + 1`, with one digit for each pig.

### Why fewer pigs can't do it

With `p` pigs there are only `(rounds + 1)^p` different endings. If there are more buckets than that, two buckets must lead to the same ending. Then nothing the pigs show tells those two apart, however cleverly we choose the drinks. Changing the plan after a round doesn't help, because the change depends only on which pigs have died.

### Traps

- **Dead or alive only.** Taking `ceil(log2(buckets))` ignores when a pig died. With 16 buckets and 3 rounds it returns 4, but 2 pigs are enough.
- **Starting at one pig.** With 1 bucket the answer is 0.
- **Rounding a logarithm.** `ceil(log(125) / log(5))` can give 4 instead of 3, because the division lands just above 3. Multiplying whole numbers is exact.
- **Counting a part of a round.** With 35 minutes and a poison that takes 15, only 2 rounds fit.

### Cost

The loop runs once for each pig in the answer. The product grows by at least 2 times on every pass, so that is O(log(buckets)) time. It keeps four numbers, so it is O(1) space.
