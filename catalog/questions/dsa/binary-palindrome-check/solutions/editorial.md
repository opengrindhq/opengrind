## Rebuild the number from its bits

A palindrome check needs the first bit and the last bit side by side. A number hands you its last bit easily, as `n % 2`, but not its first.

The direct way is to write `n` out as binary text, reverse the text, and compare the two. For 9 that is `1001` both ways. It is correct, and it takes one step per bit. But it builds two texts, each as long as the binary form, to answer one question about a number.

We can skip the texts. Take the bits off the end of `n` one at a time, and use them to build a second number. The bit taken first ends up at the front, so the second number is `n` read backwards. Call it `backwards`, and call what is left of `n` `rest`. This saves the memory for the texts, not time: it is still one step per bit.

Two sums do the work. `rest % 2` is the last bit of `rest`, and dividing `rest` by 2 removes it. Doubling `backwards` moves its bits up one place, which leaves room for the new bit at the end.

The picture below runs this on 9. Watch the first bit moved: each later step pushes it closer to the front.

<figure data-figure="builds-back"></figure>

### Why it is correct

When `rest` is 0, every bit has been moved, in the opposite order. A number has only one binary form without leading zeros. So `backwards` equals `n` exactly when the two rows of bits are the same.

One case looks risky. If `n` ends in 0, that 0 goes to the front of `backwards`, where it adds nothing to the value. The picture below shows it on 10.

<figure data-figure="ends-in-zero"></figure>

Losing that 0 can never make the answer wrong. `backwards` is left with fewer bits than `n`, so it is smaller. And `false` is right, because `n` starts with 1 and ends with 0.

### Three near misses

**Checking only the ends.** The first and last bits can match while the middle does not. The picture below shows it on 11, the test `eleven`.

<figure data-figure="middle-differs"></figure>

**Always making 64 passes.** A 64-bit variable has zeros above the first 1 of `n`. They are not part of its binary form. Moving them too leaves the bits of `n` at the wrong end, so 3 no longer matches itself. The test `three` catches this. Stop when `rest` is 0.

**Checking the decimal digits.** 6 reads the same both ways in base ten, but its binary form is `110`. The test `six` catches this.

### Cost

Each pass removes one bit, and `n` has about log₂ n of them. That is O(log n) time, at most 50 passes for 10^15. The loop keeps a few numbers whatever the size of `n`, so it takes O(1) space.

`backwards` never has more bits than `n`, so a 64-bit integer always holds it. In Java and C++, a 32-bit `int` would be too small.
