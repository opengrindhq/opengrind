## Check every pair on each count

One count over two fixed arrays is easy. Here the second array keeps changing, and the counts keep coming.

The simplest way keeps both arrays as they are. An `add` changes one value. A `count` adds each value of `nums1` to every value of `nums2`, and counts the sums that equal the total.

The picture below runs the first example. Watch the second grid: one value of `nums2` changed, and all twelve sums are worked out again.

<figure data-figure="every-sum"></figure>

It is correct, because no pair is skipped. But one count over 1,000 and 100,000 values makes 100 million sums, and there may be 1,000 counts. That is O(n1 × n2) time per count, with n1 and n2 the lengths of the arrays. The space is O(n1 + n2).

## Count each value and look up the partner

Pick one value `x` from `nums1`. Its partner has no choice left: it must be `tot - x`. So we never need to try the other values of `nums2`. We only need to know how many positions hold that one.

Repeated values multiply. The picture below draws each pair that makes 7 as a line.

<figure data-figure="joined"></figure>

So keep two hash maps, one for each array. Each maps a value to the number of positions that hold it. A hash map finds the number for a value in about one step.

For each different value `x` in `nums1`, the pairs are:

`positions of nums1 holding x × positions of nums2 holding tot - x`

A count adds these up. The picture below runs both counts of the first example. Watch the green value: it is the only one looked up at each step.

<figure data-figure="lookups"></figure>

### Keeping the counts right

An `add` moves one position from its old value to a new one. The old value's count goes down by one, and the new value's count goes up by one. Every other count is still true.

The call gives a position, not a value. So we also keep `nums2` itself, to read the old value there. The picture below runs the whole test, one call at a time.

<figure data-figure="one-move"></figure>

### Why it is correct

Every pair has one value from `nums1`, and we go through each different value once. So no pair is missed and none is counted twice. The product counts every choice of positions that hold the two values.

### The traps

- **Repeats in `nums1`.** On the test `repeat-in-nums1`, both 1s pair with the 2, so the answer is 2. A set keeps one 1 and returns 1.
- **The old value's count.** On `adds-then-count`, an add turns one 2 into a 5. If the count of 2 stays at three, the first count returns 3 instead of 2.
- **The array itself.** On `repeated-adds`, the same position grows three times. If the array isn't updated, every add starts again from 1, and the count returns 0 instead of 2.

### Cost

An `add` changes two counts, so it takes O(1) time on average. A `count` does one lookup for each different value in `nums1`. That is at most 1,000 lookups, however long `nums2` is. This is why we walk `nums1` and look up in `nums2`: the short array sets the cost.

The maps and the array take O(n1 + n2 + a) space after `a` adds, because each add can bring one new value into the map.
