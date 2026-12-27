## Try each gap, then pair values from the smallest up

Every number in `nums` has a partner, and the two are exactly `2k` apart. But we know neither `k` nor who pairs with whom.

The plain way is to split the numbers into two halves in every possible way and check each split. The number of splits roughly quadruples with each entry of `arr`, so this is far too slow.

### Find the few values k can have

Look at the smallest number. It can't be a higher number, because its partner would be smaller still. So it is a lower number, and its partner is somewhere in `nums`.

We don't know which number that is, so try each one. The gap between the two is `2k`, and half the gap is `k`. A gap of zero or an odd gap gives no valid `k`.

The picture below does this for `[7, 3, 1, 8, 3, 5, 4, 7]`. Each column is one possible partner of the 1.

<figure data-figure="tries"></figure>

A list of `N` numbers leaves at most `N - 1` values of `k` to test.

### Test one k

Now `k` is fixed. The smallest number is lower, so its partner is the number `2k` above it. Take both out.

Some other number is now the smallest one left. Nothing smaller remains to be its partner, so it must be lower too. The same reason works every time, so there is never a choice. Making the one safe choice at each step, and never undoing it, is called a greedy algorithm.

In code, handle all copies of a value at once:

1. Count the copies of each value in a hash map.
2. Walk the different values from smallest to largest. Skip a value with no copies left.
3. The copies left are all lower numbers. Take as many copies of `value + 2k`. If there are too few, this `k` is wrong.
4. For each pair, add `value + k` to `arr`.

The picture below shows the two values of `k` that get this far. Watch the 4 on the first line, and the two 3s on the second.

<figure data-figure="pair-up"></figure>

### Why the answer is right

When a `k` pairs up every number, the pairs really do split `nums` into a lower and a higher list. So the array fits, and we can stop.

When a partner is missing, no other pairing could save that `k`, because every pair so far was forced. And the true `k` is always among those tried, since the smallest number's partner is in `nums`.

### The trap: the smaller half

It is tempting to sort the numbers and call the smaller half the lower list. On `[1, 5, 8, 12]` that pairs 1 with 8, a gap of 7, which is odd. The real pairs are 1 with 5 and 8 with 12. A higher number can be smaller than another lower one.

### Cost

Let `N` be the length of `nums`. Sorting once takes O(N log N). There are at most `N - 1` values of `k`, and testing one counts and walks the numbers in O(N). Together that is O(N²) time, about 4 million steps for 2,000 numbers. The counts and the answer take O(N) space.
