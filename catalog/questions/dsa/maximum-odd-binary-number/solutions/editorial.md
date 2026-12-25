## Step down from the largest number

The same bits can be put in many orders. We want the largest one, but the largest order of all is often even.

Reordering never changes how many 1s there are. So any odd number of the same length, with the same number of 1s, is an order of our bits.

That gives a simple way to search. Start at the largest number with `n` bits, which is all 1s. Step down through the odd numbers. The first one with the right number of 1s is the answer.

The picture below runs this on `"010110"`, which has three 1s. Watch the last column.

<figure data-figure="step-down"></figure>

It is correct, because every larger odd number was tried first. But there are 2ⁿ⁻¹ odd numbers with `n` bits. A string with a single 1 goes through all of them. Each has `n` bits to look at, so this is O(2ⁿ × n) time, with O(n) space for the number being tried. For 100 bits it would never finish.

## Count the 1s

We don't have to search, because two facts decide where every bit goes.

**The last bit must be 1.** In binary, every place but the last is worth an even amount: 2, 4, 8 and so on. Only a 1 in the last place makes the number odd.

**The other 1s belong on the left.** A place further left is always worth more. So moving a 1 left, into a place that holds a 0, makes the number larger.

The picture below starts from the same string and makes one move at a time. Watch the sum: the first move makes it odd, and the next two make it grow.

<figure data-figure="moves"></figure>

When the moves run out, the 1s are packed at the front, then come the 0s, then the closing 1. Where the bits started made no difference. Only how many there are of each matters.

So we don't need the moves either. Count the 1s and call that `ones`. The rest are `zeros`. The answer is `ones - 1` 1s, then all the 0s, then a single 1.

The next picture reads the string once. Each 1 it meets claims a place in the answer.

<figure data-figure="claim"></figure>

### Why nothing is larger

Take any odd order of the bits. If a 1 before the last place has a 0 somewhere to its left, swapping the two gives a larger odd number. So the largest order has no such pair, and only one order is like that.

Two near-misses break one fact each. Sorting the 1s to the front forgets the last bit: on `"110"` it returns `"110"`, which is even, but the answer is `"101"`. Moving one 1 to the end and leaving the rest alone forgets the other 1s. On `"0110"` it returns `"0101"`, but the answer is `"1001"`.

A single 1 needs no special case. Then `ones - 1` is 0, so nothing leads, and `"0100"` becomes `"0001"`.

### Cost

Counting reads each bit once, and building the answer writes each bit once. That is O(n) time. The returned string takes O(n) space, and besides it we keep only two counts.
