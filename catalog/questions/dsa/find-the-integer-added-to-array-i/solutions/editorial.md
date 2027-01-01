## Try every possible shift

One number `x` was added to every value, but the order was lost. So we can't tell which value of `nums2` came from which value of `nums1`.

We do know that `nums1[0]` became *some* value of `nums2`. Take each value of `nums2` in turn. If `nums1[0]` became that value, then `x` is that value minus `nums1[0]`.

To test an `x`, add it to all of `nums1`. Sort the result and compare it with a sorted `nums2`. Sorting removes the order, so only the values and their counts matter.

The picture below runs this on the fourth example. It also places both lists along a line of values. Watch the upper row: its four values always move together.

<figure data-figure="try-shifts"></figure>

It is correct, because the real `x` is always among the ones we try. But it does far more work than needed. Each of the `n` shifts costs a sort, so this is O(n² log n) time. The sorted copies take O(n) space.

## Compare the lowest values

Adding the same `x` to every value slides the whole pattern along the line. It never changes which value is lowest. So the lowest value of `nums1` became the lowest value of `nums2`.

That gives us one pair we can be sure of, without trying any shift. The difference of the pair is `x`.

The picture below finds both lowest values in one pass. Green marks the lowest so far in each list. A value is crossed out once we know it isn't the lowest.

<figure data-figure="left-ends"></figure>

The lowest values are 1 and 3, so `x` is 3 - 1 = 2. They sit at different positions in their lists, and that doesn't matter.

### Why it is correct

Take any two values of `nums1`. After both grow by `x`, the smaller one is still the smaller one. So the lowest value stays the lowest, even when `x` is negative. Repeated values are fine too, because every copy of the lowest value moves to the same place.

The highest values would work just as well. The first values would not, because the lists can be in different orders. On `nums1 = [3, 1, 2]` and `nums2 = [2, 3, 1]`, subtracting the first values gives -1. The answer is 0.

Subtract in the right direction: `nums2` minus `nums1`. The other way round gives `-x`.

### Cost

One pass reads each list once, so this is O(n) time. Only the two lowest values are stored, so it is O(1) space.
