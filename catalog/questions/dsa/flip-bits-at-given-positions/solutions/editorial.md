## Add or subtract what the bit is worth

We are given a position, but we have to change a number. So the first question is what one flip does to the number.

Each bit has a worth: 1, 2, 4, 8 and so on, doubling at each position. A number is the sum of the worths of its bits that are 1. So turning a 0 into a 1 adds that bit's worth, and turning a 1 into a 0 takes it away.

For each listed position, start at 1 and double until you reach the bit's worth. Divide the number by that worth and take the remainder by 2, which gives the bit. Then add or subtract.

The picture below runs this on 5, flipping positions 2, 3, 2 and 4. Watch position 2, which comes up twice.

<figure data-figure="worth-change"></figure>

Each step changes exactly one bit, because the amount added or taken away is that bit's worth. The bit must be read from the current number, not from `num`. On `num = 1`, `positions = [1, 1]`, reading `num` both times subtracts 1 twice and returns -1. The answer is 1.

Finding a worth takes up to 30 doublings, so `n` positions cost up to about 31 × `n` steps. That is O(n) time, since 31 is fixed, and O(1) space. It is fast enough. But it repeats the doubling for every position, and it has to ask which way each flip goes.

## Flip each listed position with a mask

Flipping is the same act for a 0 and for a 1: write the opposite. One operation does that without asking which bit is there.

That operation is XOR, short for exclusive or and written `^`. It compares two numbers column by column, and writes `1` where the bits differ and `0` where they match. So XOR with `1` turns a bit into its opposite. XOR with `0` leaves the bit as it was.

We want one bit to flip and all the others to stay. So we need a number with a `1` at position `p` and a `0` everywhere else. Such a number is called a mask. Shifting a `1` left by `p - 1` places makes it in one step: `1 << (p - 1)`.

The picture below runs the same example. In each step, compare the three lower rows column by column.

<figure data-figure="mask-flip"></figure>

### Why repeats need no special care

Every listed position gets its own XOR, in order, so each flip acts on what the last one left. Two flips of one bit cancel, and three act like one.

That is why you can't remove repeats from the list first. On `num = 6`, `positions = [2, 2, 3]`, the two flips of position 2 cancel, and the answer is 2. Without the repeat, position 2 flips once, and the result is 0.

### Two near misses

OR with the mask also turns a 0 into a 1. But it leaves a 1 alone, so it can never turn a bit off. On `num = 12`, `positions = [3]`, it returns 12, and the answer is 8.

Shifting by `p` puts the `1` one position too high, because position 1 needs no shift at all. On `num = 10`, `positions = [1, 3]`, that returns 0 instead of 15.

### Cost

Each position takes one shift and one XOR, so the time is O(n). Only a few numbers are kept, so the space is O(1).
