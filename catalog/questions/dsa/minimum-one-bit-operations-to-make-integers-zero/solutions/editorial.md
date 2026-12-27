## Search every reachable number

A move that helps is hard to spot. Clearing the top bit of 100 takes seven moves, and the first of them turns a 0 into a 1.

So start with a method that needs no insight. Treat each number as a place and each allowed move as a step to another place. Breadth-first search visits the places in order of distance, using a queue, a line where the first in is the first out. The first time it takes 0 from the queue, it has the fewest moves.

The picture below runs it on `n = 6`, which is 110. Watch where the blue spreads.

<figure data-figure="search"></figure>

It is correct, because nearer numbers are always taken first. But it also walks away from 0 just as far as it walks towards it. The answer can be close to 2ᵇ, where `b` is the number of bits in `n`. So the search takes O(2ᵇ) time and space. For `n` near a billion that is over a billion numbers, which is too many.

The spread shows something useful, though. Every number except 0 has exactly two moves, and 0 has one. Every number can also reach 0, so nothing is left in a loop of its own. So the numbers form a single road that ends at 0, and the answer is how far along it `n` stands.

## XOR of every shift

We can work out that distance without walking. Take the road from 100 to 0 and fold it in half, as in the picture below.

<figure data-figure="fold"></figure>

The first bit can flip only when the other bits read 10. So the road takes them from 00 out to 10, flips the first bit, and takes them back to 00 the same way. The same happens at every size, with one more bit each time. A road that starts at a 1 followed by `k` zeros visits every number of `k + 1` bits once, so it is 2ᵏ⁺¹ − 1 moves long.

That gives a rule. **Remove the top 1 of `n` and find the moves for the rest. Subtract that from the length of the road.** For 110 the rest is 10, which needs 3 moves, so the answer is 7 − 3 = 4.

Now write it in binary. The length, 7, is 111. Subtracting from all ones turns over every bit: 111 − 011 = 100. So each 1 in `n` turns over its own bit of the answer and every bit to its right.

XOR does this turning over: it flips a bit wherever the other number has a 1. Shift `n` right one place at a time, and each 1 passes over exactly the bits it must flip. The picture below runs it on 110. Follow one colour down to the right.

<figure data-figure="slide"></figure>

### Why one shift isn't enough

`n ^ (n >> 1)` looks close, but it lets each 1 reach only one place past its own. For `n = 4` it gives 110, which is 6. The 1 never reaches bit 0, and the right answer is 111, which is 7. Keep shifting until nothing is left.

### Cost

There is one pass for each bit of `n`, at most 30 here. That is O(log n) time. Only `n` and the answer are stored, so it is O(1) space.
