## Try every number from n down

Walk the numbers from n down to 2. The first one that divides n and is prime is the largest prime factor. If none is found, the answer is -1, which only happens for n = 1. The walk can take up to `n` steps, so for `n` near `10^9` it is far too slow, though it is correct. `O(n)` time, `O(1)` space.

## Divide out factors up to the square root

Try divisors d = 2, 3, 4, and so on, while d times d is at most the leftover number. Each time d divides the leftover, divide it out and remember d. Keep the same d, since it may divide again.

Why it works: once every divisor up to the square root has been removed, anything left above 1 has no factor that small, so it must be prime. Every prime removed earlier is below d, and the leftover prime is at least d, so it is the largest. If nothing is left above 1, the last prime found is the answer.

On the example `n = 60`: start with d = 2. It divides 60 twice, leaving 15, and the largest so far is 2. Next, d = 3 divides 15 once, leaving 5, and the largest is now 3. For d = 4, 4 times 4 is 16, which is more than 5, so the loop stops. The leftover 5 is above 1, so the answer is 5.

The loop tries at most about the square root of n divisors, so the time is `O(sqrt(n))`, and the space is `O(1)`. For `n` up to `10^9` that is around 31,600 tries.
