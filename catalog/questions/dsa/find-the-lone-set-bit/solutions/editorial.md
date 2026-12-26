## Test for a single set bit, then read its position

Finding a set bit is easy. The hard part is being sure it is the only one.

The plain way looks at every bit from the right. It counts the set bits and remembers the position of the last one it met. At the end, a count of 1 means that position is the answer. The limit on `n` keeps it to 30 bits, so this is at most 30 looks. That is already fast. It is only more work than the question needs.

We don't need the count. Take away the lowest set bit, the 1 furthest right, and see whether anything is left.

Subtracting 1 does most of the work. The bits after the lowest set bit are all zeros, so the subtraction has to borrow from it. That bit becomes 0 and the zeros after it become ones. The bits to its left don't change.

Then `n AND (n - 1)` keeps a 1 only where both numbers have one. The picture below builds it for 32, one row at a time.

<figure data-figure="lone"></figure>

Why can't this miss a second set bit? A second one would have to be to the left of the lowest, and the subtraction never reaches that far. It would be 1 in both numbers, so the AND would keep it. Watch the blue bit do this in 40.

<figure data-figure="second-bit"></figure>

So for any `n` above zero, the AND gives 0 exactly when `n` has one set bit.

### Reading the position

When the test passes, the set bit is the leftmost bit of `n`. Everything after it is 0. So the length of `n` in binary is its position: 32 is `100000`, six bits, and the answer is 6. This length is called the bit length, and most languages can compute it. In C++ we count it by shifting right until nothing is left.

Don't subtract 1 from the length. That counts positions from 0, and the test `bit-two` catches it: 2 is `10`, and its set bit is at position 2.

### Zero needs its own check

Zero has no set bit, so ANDing it with anything gives 0. Without the check that `n` is above zero, it passes the test. The picture below shows the code without that check on the test `zero-input`.

<figure data-figure="zero-slips"></figure>

### Stopping too soon

Another tempting idea shifts right until it meets a set bit, then returns that position. It is right when there is only one. The picture below runs it on 40. The test `low-set-high-set`, which is 10, catches it too.

<figure data-figure="stops-early"></figure>

### Cost

The test is one subtraction, one AND and two comparisons. Reading the position takes at most 30 shifts in C++, and one built-in call in the other languages. `n` never has more than 30 bits, so the time is O(1). The space is O(1) as well, since we keep a few integers at most.

Against looking at every bit, this doesn't change the O(1) cost here. What it saves is the count, and the test itself has no loop.
