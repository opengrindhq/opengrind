## Try every group of k numbers

Two numbers can share a bit without looking alike: 5 and 12 both have a 1 in the 4s place. So the values themselves say little. We have to look at their binary digits.

One plain way starts from the rule. If at least `k` numbers have a 1 in some place, then we can pick `k` of them as a group. Their AND keeps that 1, because an AND has a 1 only where every member has one.

So try every group of `k` entries. Work out its AND, and add its ones to `result` with an OR.

The picture below does this for the fourth example, `nums = [14, 13, 5, 12]` with `k = 3`. Watch the AND row: it says which places the blue rows share.

<figure data-figure="every-group"></figure>

This is correct, because no group is skipped. But the same place keeps being found again. All four groups found the 4s.

The number of groups also explodes. With 50 numbers and `k = 10` there are about 10 billion. The time is O(C(n, k) × k), where C(n, k) is the number of groups of `k`. The space is O(n) for the positions.

## Count each bit position

We never needed to know which numbers form a group. We only needed to know whether there are enough of them. **So one count per column settles it.**

The picture below looks at two columns of the same list. One has enough ones, and one has too few.

<figure data-figure="one-column"></figure>

Each column depends only on its own ones. So take them one at a time: count the ones, compare the count with `k`, and write the digit.

<figure data-figure="count-columns"></figure>

In code, `(x >> bit) & 1` moves the digit we want to the end of `x` and reads it. Then `result |= 1 << bit` switches that one bit on in the result and leaves the others alone.

### Why it is correct

The task defines each bit of the answer by one count, and the loop makes exactly that count. No bit changes another: in binary, a 1 in one place never carries into the next. So the digits can be decided in any order.

### Two mistakes

The first is asking for more than `k`. The rule is at least `k`, so a count equal to `k` is enough. On `nums = [6, 6, 1]` with `k = 2`, the test `exactly-k`, a loop that uses `>` returns 0. The answer is 6.

The second is stopping too early. Values go up to 2^31 - 1, which has a 1 in all of bits 0 to 30. That is 31 places. A loop over only 30 of them returns 1073741823 on the test `top-value-pair`, but the answer is 2147483647.

### Cost

There are 31 places, and each takes one pass over the list. That is 31 × n steps. The 31 doesn't grow with the list, so this is O(n) time. Only `count` and `result` are kept, so it is O(1) space.
