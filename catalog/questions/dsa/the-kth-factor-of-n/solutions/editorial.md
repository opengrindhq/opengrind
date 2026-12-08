## Test every number up to n

Go through the numbers from 1 to n. Each one that divides n with no remainder is a factor, and they come out already in increasing order. Count them as you go. When the count reaches k, return that number. If the loop ends first, there are fewer than k factors, so return -1.

This is correct and simple. It takes O(n) time, and with n at most 1,000 that is fast enough. It is the right answer to write first.

## Pair each small divisor with its partner

Every divisor d of n comes with a partner, n divided by d. If d is small, its partner is large. So the factors can be found by testing only the numbers up to the square root of n.

For each d that divides n, record d in a list of small factors. Record n divided by d in a second list, unless it equals d. Then the full sorted list of factors is the small list followed by the partner list in reverse.

Take `n = 6` with k = 3. Testing d = 1 gives the small factor 1 and the partner 6. Testing d = 2 gives the small factor 2 and the partner 3. The small list is 1, 2 and the partner list is 6, 3. Reversed, the partners give 3, 6. The joined list is 1, 2, 3, 6, so position 3 holds 3.

The loop runs up to the square root of n, so time is O(√n). The two lists hold at most about √n values each, so space is O(√n).
