## Scan for the gap

In a plain sorted list, you walk until a bigger value and insert before it. A circle has no such rule. It can start in the middle of the order, and a new smallest value has nothing below it to follow.

The slow way is to try every place. Insert the value, then go round the whole circle to see if it is still sorted. With `n` places and `n` values to check each time, that is O(n²).

But an insert changes only one spot. The value lands between two neighbours, and every other pair stays as it was. So we can ask each pair of neighbours, each gap, one question: which values can go here?

- **The values rise or stay equal**, from `cur` to `nxt`. The gap takes `cur` to `nxt`, both ends included.
- **The values fall.** This happens at one place only, where the largest value meets the smallest. Call it the drop. It takes anything as large as `cur` or larger, and anything as small as `nxt` or smaller.

The picture below inserts 3 into the circle 4, 6, 1, 2, 2. Beside the ring, each row is a gap and each column is a value it could take. Watch the columns fill.

<figure data-figure="every-gap"></figure>

The last gap joins the end of the list back to its start. In code, that is `(k + 1) % n`: after the last position, the next one is 0.

### Why every value has a place

Take a circle with at least two different values. Start at its smallest and go round. The rising gaps join end to end, so together they take everything from the smallest value to the largest. The drop takes everything outside. No value is left over, so we stop at the first gap that takes ours.

The drop is the part that is easy to forget. The picture below inserts 0, which is below every value in the circle. No rising gap can take it.

<figure data-figure="at-the-drop"></figure>

### Equal values

Both ends of a gap must be included. Suppose the test is strict, `cur < insert_val < nxt`. The picture below runs that version on 1, 3, 3, 4 and inserts another 3.

<figure data-figure="equal-refused"></figure>

There is one circle with no drop: every value is the same. Then each gap takes only that value, and any other new value is refused all the way round. The picture below shows it.

<figure data-figure="no-drop"></figure>

So when the loop ends without a place, insert after the starting node. It never goes in front, because the starting node must stay first. An empty circle has no pairs at all, so return the new value alone before the loop.

### Cost

The walk looks at each gap at most once, so it is O(n) time. Copying the list with the new value in it is O(n) too, and that new list is the O(n) space.

If the circle is given as real linked nodes, the same walk works with `cur` and `cur.next`. Stop when you are back at the starting node. Linking in one new node then needs only O(1) space.
