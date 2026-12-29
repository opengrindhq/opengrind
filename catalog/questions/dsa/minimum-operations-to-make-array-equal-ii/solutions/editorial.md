## Check the differences, then count the positive ones

Every move changes two positions at once. There are many pairs to choose from, and it isn't clear which choice wastes no moves, or whether any moves can work at all.

We could act the moves out one at a time. But `k` can be 1 and values reach a billion, so there can be trillions of moves to act out. We have to count them without making them.

### What one move does

At each position, look at the **difference**, `nums1[i] - nums2[i]`. Above zero, the value is too high. Below zero, it is too low.

The picture below draws each difference of the first example as blocks of size `k`. Watch what each move does to one block and one space.

<figure data-figure="blocks"></figure>

So **a move carries one block of `k` from a value that is too high to one that is too low**. The number of moves is the number of blocks above the line. That is the sum of the positive differences, divided by `k`.

We never have to choose pairs. Any block fits any space, so every order gives the same count.

### When it can't be done

The count is only right when the blocks fit. Two things can go wrong.

**A difference may not be a whole number of blocks.** The picture below runs the third example, where one target can't be reached.

<figure data-figure="leftover"></figure>

**The blocks and the spaces may not match in number.** A move adds `k` and takes `k`, so the total of `nums1` never changes. The differences must therefore add up to zero. The version below forgets that.

<figure data-figure="unpaired"></figure>

### The whole pass

One pass checks both rules and counts. The picture below runs it on the first example. Watch `net`: it may leave zero on the way, but it must end there.

<figure data-figure="one-pass"></figure>

### Why it's correct

Fewer moves can't work: each move takes at most `k` off the total that is too high. This many always do. While the differences add up to zero and one value is too high, another must be too low. Both are off by at least `k`, so a move between them never overshoots.

### The traps

**`k` equal to 0.** A move then changes nothing, so the answer is 0 if the lists already match and -1 if not. Check this first. Otherwise the remainder test divides by zero.

**Trusting that the differences cancel.** Take `nums1 = [5, 1]`, `nums2 = [1, 5]` and `k = 3`. The differences 4 and -4 cancel, but neither is a multiple of 3. The answer is -1. Without the multiple check, 4 ÷ 3 rounds down to 1.

**A sum that is too small a type.** With 100,000 values up to a billion, the sum can reach about 50 trillion. C++ and Java need 64-bit sums.

### Cost

We look at each position once and do constant work there, so this takes O(n) time. We keep only two sums, so it takes O(1) extra space.
