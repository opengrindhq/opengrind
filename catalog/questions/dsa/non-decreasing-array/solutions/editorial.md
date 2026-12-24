## Remove each value in turn

One change sounds easy to test, but the new value can be any integer. We can't try them all.

We don't need to. Take the value out and look at the others. If they are in order, some value fits the gap: a copy of a neighbour always does. If they are not, no new value can help, because the pair that goes down is still there.

So leave out each position in turn and check the rest. The picture below runs this on the first example. Watch the bottom row: red marks the first pair that goes down.

<figure data-figure="remove-each"></figure>

This is correct, because it tries every position. But each check may read the whole list again. That is O(n²) time, up to 10⁸ steps for 10,000 values, which is too slow. Copying the rest takes O(n) space.

## One scan with one allowed change

Most positions were never worth trying. Call a place where a value is bigger than the next one a drop. **Only a change to one of the drop's own two values can mend it.** That leaves two options:

- **Lower the left value to the right one.** The value before the drop blocks this if it is bigger than the right value.
- **Raise the right value to the left one.** The value after the drop blocks this if it is smaller than the left value.

So scan the list once, comparing neighbours. At the first drop, check those two blockers. The picture below runs this on the fourth example, where 8 is followed by 5. The 4 before them is no obstacle, so 8 can come down. Two rows of cells show the values around the drop after each option, with any clash in red.

<figure data-figure="lower-fits"></figure>

In the first example, the value before the drop is in the way. The right value goes up instead.

<figure data-figure="raise-fits"></figure>

Sometimes both sides are blocked. On `[3, 4, 2, 3]`, there is one drop and still no answer. Counting drops alone gets this wrong.

<figure data-figure="both-blocked"></figure>

A second drop also ends the scan. The last picture shows this on the second example.

<figure data-figure="second-drop"></figure>

### Why it's correct

Each option moves a value only as far as the drop needs. Moving it further would only bring it closer to a clash. So if both are blocked, no change works.

Two drops can't share one repair. If they are apart, they have no value in common. If they touch, as in 9, 8, 7, the first value is bigger than the third, so nothing fits between them.

When there is no value before the drop, nothing blocks lowering. When there is none after it, nothing blocks raising. The code handles both ends by using a value that passes the check.

### Cost

The scan visits each pair once and does constant work there, so it is O(n) time. It keeps a flag and a few values, so it is O(1) space. This is a greedy scan: it settles each drop on the spot and never goes back.
