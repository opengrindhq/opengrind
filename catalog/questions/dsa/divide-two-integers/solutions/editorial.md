## Subtract the divisor until too little is left

A quotient is a count: how many whole copies of the divisor fit in the dividend. Counting them is easy. The hard part is that there can be two billion.

Signs only get in the way, so set them aside first. The answer is negative when exactly one input is negative. Take the absolute value of both numbers and work with those.

Now subtract the divisor again and again, and count. Stop when less than one divisor is left. The leftover is the fraction, and dropping it rounds toward zero.

The picture below divides -11 by 2.

<figure data-figure="one-copy"></figure>

That took five steps for a count of five. The number of steps is always the size of the quotient, so the time is O(n), where `n` is |dividend| / |divisor|. The space is O(1). For 2,147,483,647 over 1, that is more than two billion subtractions, which is too slow.

## Subtract the largest doubled chunk that fits

One step should remove many copies at once. We can't multiply the divisor, but we can add it to itself. That gives two copies. Add that to itself for four, then eight.

So build a list of chunks, each twice the last. Beside each, keep the number of copies it holds. Stop at the first chunk longer than the dividend, because it can never be cut from it. If even the divisor is longer, the list stays empty and the count is 0.

<figure data-figure="double-up"></figure>

Now cut with the largest chunk first and work down. If a chunk fits in what is left, subtract it and add its copies to the count. If it doesn't, skip it. In the picture below, watch the chunk 4: only 3 units are left, so it is one unit too long.

<figure data-figure="cut-chunks"></figure>

Two cuts found what took five before: 4 + 1 copies. For 2,147,483,647 over 1, 31 cuts replace two billion. This is long division in base two. In code, a left shift by one (`<<= 1`) does the doubling. JavaScript's shift works on 32 bits and would overflow, so its code adds the chunk to itself.

### Why one try per chunk is enough

Before each try, what is left is less than twice the chunk. That holds at the start, because twice the largest chunk was too long. After the try, what is left is less than the chunk itself, whether we cut it or skipped it. That is twice the next chunk, so it holds again.

The last chunk is the divisor. After it, less than one divisor is left, so no copy was missed.

### The two traps

**Rounding.** Put the sign back at the end. A floor operation on signed numbers rounds down, not toward zero: `-7` over `2` becomes -4, but the answer is -3.

**The one overflow.** `-2147483648` over `-1` is 2147483648, one more than a 32-bit integer holds. Apply the sign, then clamp to the range. The absolute value of -2147483648 has the same problem, so C++ and Java use 64-bit integers inside.

### Cost

Chunks double, so there are at most 32 of them for 32-bit inputs. We build each once and try each once. That is O(log n) time, where `n` is |dividend| / |divisor|. The list of chunks takes O(log n) space.
