## Try every group

Checking one group is easy: work out its AND and see whether it is above 0. The trouble is how many groups there are.

The plainest way tries them all. For each group, find its AND and its size. Keep the largest size whose AND is above 0.

The picture below does this for the fourth example, `candidates = [1, 6, 2]`. Watch the row under the numbers. A 1 appears there only when every blue number has a 1 in that column.

<figure data-figure="every-group"></figure>

This is correct, because no group is skipped. But each extra number doubles the number of groups. With `n` numbers there are 2^n - 1 of them, and each takes up to `n` steps, so this is O(2^n × n) time. The space is O(1). Thirty numbers already make about a billion groups.

## Count per bit

Look at what kept a group alive in that picture. It was always a column where every member has a 1. **So a group works exactly when all its numbers have a 1 in the same column.**

That lets us start from the column and not from the group. The picture below takes a group that works in the first example, then asks who else could join it.

<figure data-figure="one-column"></figure>

For one column, the largest group is every number with a 1 there. We only need to count them. Do that for each column, and the largest count is the answer.

The picture below does so on the same list, starting from the last column. Watch the best count: it changes only when a fuller column turns up.

<figure data-figure="count-columns"></figure>

A column of binary digits is called a bit position, or bit for short. Bit 0 is the last one. In code, `(x >> bit) & 1` moves the digit we want to the end of `x` and reads it.

### Why it is correct

Any group that works has a column where all its members have a 1. So it can't be larger than that column's count. And each count above 0 is a real group: take the numbers with a 1 in that column, and their AND keeps that 1. The largest count is therefore both reachable and impossible to beat.

### Two mistakes

It is tempting to walk the list once and keep every number that fits. The picture below tries it on `[7, 6, 1, 1]`.

<figure data-figure="keep-if-it-fits"></figure>

The walk returns 2, but the answer is 3. An early choice can wipe out the best column. The test `greedy-trap` catches it.

The other mistake is reading too few columns. The largest value is 10^7. That is more than 2^23 and less than 2^24, so it needs 24 columns, bits 0 to 23. On `[8388608, 8388608, 8388608, 1]`, a loop over only 20 columns returns 1, but the answer is 3. The test `high-bit-trap` catches it.

### Cost

There are 24 columns, and each takes one pass over the list. The 24 doesn't grow with the list, so this is O(n) time. Only `count` and `best` are kept, so it is O(1) space.
