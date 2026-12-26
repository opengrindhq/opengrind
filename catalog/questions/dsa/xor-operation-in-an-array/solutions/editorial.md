## Fold the values by XOR

We are given a rule for an array, not the array itself. The obvious way is to follow the rule literally: build all `n` values, store them, then XOR them together. That is correct, and it takes O(n) time. But it also keeps `n` numbers in memory. Do we need them all at once?

Look at what one XOR does. Think of a number as a row of bits, its digits in binary. XOR a value into a running number, `result`, and the value's ones flip those bits of `result`. Its zeros leave the rest alone.

So each XOR needs only two things: `result` so far and the next value. The rule gives any value from its index, as `start + 2 * i`. A value can be built, folded into `result` and forgotten.

Start `result` at 0, a row of zeros. The picture below runs this on the third example, with `n = 5` and `start = 10`. Watch the orange columns: a one in the value always flips the bit of `result` under it.

<figure data-figure="fold"></figure>

### Why it is correct

XOR with 0 changes nothing, so after the first pass `result` is the first value. Each later pass adds exactly one more value to the XOR. After `n` passes, every value has been folded in once, and none twice.

### Three mistakes

**Adding instead of XOR.** Addition carries into the next column, and XOR never does. With `n = 2` and `start = 5` the values are 5 and 7. Their sum is 12, but their XOR is 2. The test `two-terms-add-trap` catches it.

**Stepping by 1.** The values are two apart. With `n = 2` and `start = 0` they are 0 and 2, so the answer is 2. A loop that builds 0 and 1 returns 1. The test `two-terms-zero-start` catches it.

**Starting `result` at `start`.** The first pass folds in `start` again and flips the same bits back, so `start` drops out. With `n = 1` and `start = 7` this returns 0 instead of 7. The test `one-term` catches it.

### Cost

The loop runs `n` times with constant work each time, so this is O(n) time. Only `result` and the current value are kept, so it is O(1) space. With `n` at most 1000, there is no need for anything faster.
