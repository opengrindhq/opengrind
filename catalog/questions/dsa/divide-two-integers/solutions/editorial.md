## Subtract the divisor until too little is left

Work with the absolute values of both numbers and keep the sign apart. The answer is negative when exactly one input is negative. Subtract the divisor from the dividend, counting each subtraction, until less than the divisor is left. The count is the quotient.

This is correct and simple. But for a dividend near 2^31 over a divisor of 1, it takes about two billion subtractions. Time is O(|dividend| / |divisor|), space O(1).

## Subtract the largest doubled chunk that fits

Keep the same sign and absolute-value steps, then build chunks. The first chunk is the divisor, the next is twice it, then four times it, and so on, stopping before a chunk passes the dividend. Each chunk remembers how many divisors it holds: 1, 2, 4 and so on.

Now go back down the chunks from the largest. Subtract each chunk that still fits and add its count to the quotient. Every quotient can be built from these chunk sizes, each used at most once, so this pass finishes the division. At the end, apply the sign and clamp to the 32-bit range.

Walk through 22 divided by 3. The chunks are 3 (one divisor), 6 (two) and 12 (four). The next, 24, is too big, so the list stops there. Going down: 12 fits, leaving 10, and the quotient is 4. Next 6 fits, leaving 4, and the quotient is 6. Then 3 fits, leaving 1, and the quotient is 7. The answer is 7.

For 32-bit inputs the list has at most 32 chunks, so the time is O(log n) and the space is O(log n).
