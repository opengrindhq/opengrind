## Make the swaps

A swap can join any letter of `s1` with any letter of `s2`, so there are many first moves. It isn't clear which ones waste nothing.

We could try every sequence of swaps, shortest first. But strings of length 1,000 allow a million different first swaps. We need to know which swaps are worth making.

So look at one position at a time, as one letter over another. If the two letters match, leave them alone. If they differ, there are only two ways: `x` over `y`, or `y` over `x`.

Take two positions of the same kind, both `x` over `y`. The first needs a `y` on top. The second needs an `x` below. Trade exactly those two letters, and one swap fixes both positions.

The picture below makes the swaps on the fourth example. Watch the last two positions, where one of each kind is left.

<figure data-figure="make-swaps"></figure>

The leftover pair is the hard case. Trading a letter between positions 5 and 6 swaps `x` with `x`, or `y` with `y`, so nothing changes. We first turn position 5 over by swapping its own two letters. Now both positions are the same kind, and one more swap fixes them.

### Cost

Each position is listed once and fixed once, so this is O(n) time. The two lists and the copies of the strings take O(n) space.

## Count each kind of difference and pair them up

Nobody asked for the swaps, only how many there are. That number depends on the two counts and not on where the letters stand. So count each kind and skip the swapping.

Every two of a kind cost one swap: `x_over_y // 2 + y_over_x // 2`. If one of each kind is left over, add two.

The picture below reads the same example. A bracket marks each two of a kind.

<figure data-figure="count"></figure>

### When no swaps can help

A swap moves letters between the strings. It never changes how many `x` letters there are in all. Two equal strings hold the same number each, so the total must be even.

A matching position holds two `x` letters or none. A differing one holds exactly one. So an odd number of differences means an odd number of `x` letters, and the answer is -1. The next picture shows this on the second example.

<figure data-figure="odd-total"></figure>

If the total is even, the two counts are both even or both odd. That is why one leftover never appears alone, and why checking `x_over_y % 2` is enough.

### Why fewer swaps can't work

One swap touches two letters, so it fixes at most two positions. When both counts are even, half the total is the least possible, and we reach it.

A swap that fixes two positions always fixes two of the same kind. It keeps each count odd or even, as it was. So when both counts are odd, some swap must fix fewer than two. The number of differences stays even, so that swap doesn't lower it at all. That is one swap more than half the total, which is what our count gives.

### The traps

**Forgetting the leftover pair.** On `xxy` and `yxx` there is one difference of each kind. Halving each count gives 0, but the answer is 2.

**Halving the total.** On the same strings, half of 2 is 1. One swap can't fix two different kinds.

**Rejecting odd counts one by one.** Both counts are 1 there, yet the strings can be made equal. Only an odd total is impossible.

### Cost

One pass reads each position once, so this is O(n) time. We store two counts, so it is O(1) space.
