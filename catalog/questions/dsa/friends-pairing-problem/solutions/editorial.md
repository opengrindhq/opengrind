## Split by the last friend

Call the friends 1 to n and look at friend n. Either friend n stays single, and the rest is the same problem for n - 1 friends. Or friend n pairs with one of the other n - 1 friends, and the remaining n - 2 friends form the same problem again. Adding the two cases gives `ways(n) = ways(n - 1) + (n - 1) * ways(n - 2)`, with `ways(0) = 1` and `ways(1) = 1`.

## Recursion without memory

Coding that recurrence directly is correct. But each call makes two more calls, so the work grows exponentially with n. It is fine for very small n and hopeless near 10^4.

## Build upward

Compute the counts in order, from 0 and 1 up to n, and keep only the last two. Each step is one multiplication and one addition, reduced modulo 10^9 + 7 as it goes. The intermediate products stay near 10^13, which fits in a 64-bit integer. This takes O(n) time and O(1) space.

Walkthrough with n = 4, using the example's real numbers:

- `ways(0) = 1`, `ways(1) = 1`
- `ways(2) = 1 + 1 * 1 = 2`
- `ways(3) = 2 + 2 * 1 = 4`
- `ways(4) = 4 + 3 * 2 = 10`

Check: four friends have 1 way with no pairs, 6 ways with one pair, and 3 ways with two pairs. That is 10.
