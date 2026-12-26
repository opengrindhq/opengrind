## Combine, then divide by the largest shared factor

Writing the number as some fraction is easy. The hard part is knowing when nothing more can be divided out of the top and the bottom.

### First, one exact fraction

The fractional part always has eight digits, so it counts hundred-millionths. Count the integer part in hundred-millionths too, and the two add up to one top number. The picture below does it for 2.4.

<figure data-figure="join"></figure>

So the top is `integer_part * 100000000 + fractional_part`, and the bottom is always `100000000`. Leading zeros need no care: reading a string as a number ignores them.

### Then, the factor to divide out

Dividing the top and the bottom by the same number keeps the value. To reach the simplest form in one go, divide by the largest number that divides both.

The plain way is to try every number from the bottom down, until one divides both. For 0.00000001 that is a hundred million tries, far too slow.

A shortcut is to divide both by ten while both end in zero. Watch where it stops for 0.5.

<figure data-figure="only-tens"></figure>

It leaves 5 over 10, which still share a 5.

Here is the idea that works. **Any number that divides both also divides what is left over when one is measured by the other.** So we can swap the larger number for that leftover, again and again, and never lose the factor we want.

In the next picture, watch the orange leftover become the next measure.

<figure data-figure="measure"></figure>

This is Euclid's algorithm, and the number it finds is the greatest common divisor, or gcd. In code, replace the pair `factor, other` with `other, factor % other` until `other` is 0. Then `factor` is the gcd. Python and C++ have it built in as `gcd`; Java and JavaScript write the loop.

If the top is smaller than the bottom, as for 0.5, the first round only swaps the two.

### Last, divide

<figure data-figure="divide"></figure>

### Why it's correct

The top over the bottom is exactly the number, and dividing both by one factor keeps it so. Each round of Euclid's algorithm keeps the same set of shared factors. At the end the pair is the last number and 0. The last number divides both, and nothing larger divides it, so it is the largest shared factor. Once it is divided out, the two results share only 1.

Dropping the integer part breaks this at the start. For 3.25 it gives 1 over 4, not 13 over 4.

### Cost

Every two rounds, the smaller number shrinks to less than half. It is never above a hundred million, so there are fewer than 60 rounds, against a hundred million tries. In general that is O(log n) time, where n is the top. It keeps a few numbers, so the space is O(1).

The top can reach about nine quadrillion. That needs a 64-bit integer in C++ and Java. It is still below 2^53, so a plain JavaScript number would hold it; the code uses BigInt to be safe.
