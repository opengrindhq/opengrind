## Recurse on the remaining length

A good string is a sequence of blocks: each block is a run of zeros or a run of ones. To count the ways to build a length, look at the last block. It is either a zero block or a one block, and removing it leaves a shorter length that must be built the same way. So the count for a length is the sum of the counts for the two shorter lengths. A plain recursion does this with no stored results, so it solves the same shorter lengths again and again. Its time grows exponentially with high, and it is only practical for small limits.

## Count ways for each length, forward

Keep an array ways, where ways[i] is the number of block sequences with total length i. Set ways[0] to 1, because the empty string is one way to have length 0. For each length i from 1 up to high, add ways[i - zero] when i is at least zero, and add ways[i - one] when i is at least one. Reduce the total modulo 10^9 + 7. Finally, add the counts for every length from low to high, reduced modulo 10^9 + 7. This takes O(high) time and O(high) space.

Walkthrough on example 2, with low 2, high 4, zero 1 and one 2. The counts for lengths 0 to 4 are 1, 1, 2, 3 and 5. Length 1 has one way, from the zero block. Length 2 takes ways[1] from the zero block and ways[0] from the one block, so 2. Length 3 takes ways[2] + ways[1] = 2 + 1 = 3. Length 4 takes ways[3] + ways[2] = 3 + 2 = 5. Adding lengths 2 to 4 gives 2 + 3 + 5 = 10.
