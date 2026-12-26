The strength of a group is just the product of its scores. Taking more scores doesn't always help: one more negative can turn a large product into a very negative one.

## Try every group

The simplest way is to check every group. Each score is taken or left out, so `n` scores make 2ⁿ − 1 non-empty groups. Multiply the scores of each group, and keep the largest product.

The picture below does this for `[-9, -2, -1]`. Watch when the product ends above zero. Then compare the three groups of two.

<figure data-figure="every-group"></figure>

It can't miss, because it looks at every group. The first group must set the best, since every product may be negative.

Each of the 2ⁿ groups reads up to `n` scores, so the time is O(2ⁿ · n). It keeps only two products, so the space is O(1).

With 13 scores that is 8,191 groups and about 100,000 steps, which is fast enough here. But each extra score doubles the work.

## Keep the positives, pair up the negatives

The picture above shows two things. The sign depends only on **how many negatives** the group takes. And leaving out a score costs its size, the score without its sign. So we can choose the group directly:

1. Keep every positive.
2. Keep every negative if their count is even. If it is odd, leave out the one with the smallest size.
3. Leave out every zero, because one zero makes the whole product 0.

Sorting puts the negatives in order, so the one to leave out comes last. The picture below runs this on the first example.

<figure data-figure="keep-and-multiply"></figure>

### Why it's correct

Take any group with a product above zero. It holds no zero, and an even count of negatives. Adding a missing positive never makes its product smaller, because every positive is at least 1.

For the negatives, only the sizes matter now. With an even count, taking them all gives the largest size. With an odd count at least one must stay out, and the smallest size loses the least. So no group with a product above zero beats ours. When our group isn't empty, its product is above zero, so it beats all the other groups too.

### The wrong one to leave out

The first negative in sorted order looks like the worst score, so it is tempting to leave that one out. The picture below runs that idea on the test `three-negatives`.

<figure data-figure="drop-largest"></figure>

### When nothing is kept

This happens when the list has no positive and at most one negative. Every other score is a zero. The group can't be empty, so look at what the list holds.

<figure data-figure="nothing-kept"></figure>

If there is a zero, the answer is 0. If not, the list is one negative score, and that score is the answer. Answering 0 there fails the test `lone-negative`: for `[-5]` the answer is -5.

### Cost

Sorting the negatives takes O(n log n) time, and the rest is one pass over the scores. The two lists take O(n) space. At 13 scores both approaches are fast. The gain shows on a longer list, where 2ⁿ groups are too many to try.

The product can reach 9¹³, about 2.5 trillion. That doesn't fit in 32 bits, so use a 64-bit integer.
