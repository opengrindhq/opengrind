## Write the bits as text and compare neighbours

One matching pair anywhere makes the answer `false`. So no pair can be skipped: the two lowest bits, or the two ends, say nothing about the rest.

The direct way is to write `n` in binary as text. Then compare each bit with the bit on its left, and stop at the first pair that matches. If no pair matches, the answer is `true`.

The picture below runs this on the first example, 42.

<figure data-figure="pairs"></figure>

The next one runs the same code on 8, which is `1000`. Watch the second pair: two zeros match just as two ones do. The test `one-then-zeros` catches a check that only looks for ones side by side.

<figure data-figure="pairs-stop"></figure>

This is correct, and quick for one number. A number has about log n bits, so it takes O(log n) time. Here that is at most 31 bits. The text holds every bit, so it takes O(log n) space.

## XOR the number with itself shifted, then check for all ones

The walk needs a step for each pair because the two bits sit side by side. One operation could compare every pair, if each bit sat in the same column as its neighbour.

Shifting `n` right by one place does that. Every bit moves under its right neighbour. Then XOR gives a 1 in each column where the two bits differ, and a 0 where they match. The picture below shows it on 42.

<figure data-figure="line-up"></figure>

The first column has no pair. It compares the highest 1 of `n` with the 0 filled in, so it always gives 1. Every other column is one pair. So `n` alternates exactly when `x` is all ones.

### Is x all ones?

Checking that `x` is not zero is not enough, because the first column always gives 1. We need every bit to be 1.

Add 1 to `x`. The carry turns each 1 it meets into a 0. If `x` is all ones, it clears them all and ends one place further left. So `x & (x + 1)` is 0.

<figure data-figure="all-ones"></figure>

If `x` has a 0, the carry stops there. The first bit of `x` is further left, so it stays 1 in both numbers, and the AND is not 0. The next picture shows that on 13, which is `1101`.

<figure data-figure="zero-inside"></figure>

The two lowest bits of 13 differ, so a check of those two alone says `true`. The test `trap-low-two` catches it. For `n = 1`, `x` is 1 and `1 & 2` is 0, so the answer is `true`.

In C++ and Java, keep `x` in a 64-bit integer. The largest alternating input makes `x` equal to `2^31 - 1`, and adding 1 to that overflows 32 bits.

### Cost

One shift, one XOR, one addition, one AND and one comparison: O(1) time for a number that fits in one machine word. It keeps four numbers and no text, so it takes O(1) space. The walk was at most 30 comparisons, so the time saved is small. The gain is the loop and the text you no longer need.
