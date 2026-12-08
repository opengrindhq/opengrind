## Check each number

A number has two 1s side by side exactly when it shares a 1 bit with itself shifted one place to the right. So `x & (x >> 1)` is zero for valid numbers. Test every number from 0 to n and count the valid ones. This is correct and easy to write, but the range can hold a billion numbers, so it only works for small n. O(n) time and O(1) space.

## Count while walking the bits of n

Read n in binary from the top bit. Think of the numbers below n as the ones that agree with n on some top bits, then have a 0 where n has a 1, and anything after that.

Where n has a 1 at some position, put a 0 there instead. The bits below are free, but they must not contain two 1s side by side. Let `ways[k]` be the number of binary strings of length k with no two 1s side by side. A string of length k ends in 0 or in 10, so `ways[k] = ways[k - 1] + ways[k - 2]`, starting from 1 and 2. Add `ways[k]` for each 1 in n.

If n itself has two 1s side by side, the walk stops at that point, because no number with that prefix can qualify. If the walk reaches the end, n qualifies, so add one.

On the second example, n = 10 is `1010`, with bits numbered from the top. The top 1 adds `ways[3] = 5`, for the numbers 0 to 7. The 0 that follows is matched without adding anything. The 1 at the third bit adds `ways[1] = 2`, for the numbers 8 and 9. The total is 7, and n = 10 itself is valid, so the answer is 8. Each bit costs O(1) and the walk has about log n bits: O(log n) time, and the table has O(log n) entries.
