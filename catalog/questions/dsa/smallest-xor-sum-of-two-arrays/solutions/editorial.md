## Try every order of nums2

Every pair is easy to price. What's hard is that two numbers may both want the same partner.

The obvious plan is to go through `nums1` and give each number its closest unused partner. The picture below runs it on the test `greedy-trap`. Watch what the first choice leaves for the second number.

<figure data-figure="closest-first"></figure>

The first number saves 1, and the second pays 3 more. A choice that looks best for one pair can't be trusted. We have to compare full totals.

The safe way is to try them all. Give the first number any partner, the next number any partner still unused, and so on. Each time every number is paired, compare the total with the least so far.

The picture below does this on the first example. Each path down the tree is one order of `nums2`.

<figure data-figure="every-order"></figure>

It is correct because no order is skipped. The cost is the trouble. There are `n!` orders, about 87 billion for 14 numbers. The search scans all `n` partners at each step, so it takes O(n! · n) time. It keeps one order at a time, which is O(n) space.

## Keep the least total for each set used

Look at the orange boxes in the last step above. One path used 6 then 9, for a total of 6. The other used 9 then 6, for a total of 24.

From there, both paths have the same work left: pair 5 with 2, for 7 more. So the path at 24 can never beat the path at 6. **For each set of partners used, only the least total matters.**

We don't need to store which number of `nums1` is next. Each one uses up one partner, so the size of the set tells us.

### Storing a set as a number

Give each position of `nums2` one bit, which is 1 once that number is used. The whole set then fits in one integer, called a bit mask. Using positions 0 and 2 gives binary `101`, which is 5.

The bits stand for positions, not values. In the test `repeated-values`, `nums2` holds two 2s, and each needs its own bit.

Pairing a number turns a bit on, so the mask always grows. We take the masks from 0 upwards. Every way into a mask comes from a smaller one, so its total is final before we go on from it.

In the picture below, each set has a box with its mask. Watch the boxes for two numbers: two totals arrive at each, and one goes on.

<figure data-figure="every-set"></figure>

The answer is the total in the last box, where every number is used. This is dynamic programming over subsets, or bitmask DP.

### Why nothing is missed

Every order is a path that adds one partner at a time, starting from the empty set. We try every unused partner from every set. A total is dropped only when the same set has one at least as low, and that one can finish in all the same ways.

A box must start at infinity, meaning "not reached yet". If it starts at 0, no real total can look lower. On `greedy-trap` that mistake returns 0, but the answer is 2.

### Cost

There are `2^n` masks, and each tries at most `n` partners. That is O(2^n · n) time and O(2^n) space. For 14 numbers it means 114,688 pairings, where trying every order needs billions.
