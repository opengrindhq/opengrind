## Check every substring

For each starting letter, walk to the right and track the parity of each vowel: whether it has appeared an odd number of times. Whenever all five are even, the stretch is valid, so record its length. This is O(n^2) time and O(1) space. At 500,000 letters there are over a hundred billion pairs of positions, so this is far too slow at the limits.

## One pass over the prefix states

Walk through the string once and keep the parity of each vowel so far, as one bit per vowel. That gives 32 possible states. A stretch between two positions has even counts exactly when those two positions have the same state. So for each state, remember the first position where it appeared. At each position, the candidate length is the distance back to that first position. The first occurrence is always the best left end, so no later occurrence needs remembering.

This is O(n) time and O(1) extra space, because the table never has more than 32 entries.

Walkthrough on the first example, `s = "eieio"`. The state after each letter is 0 at the start, then 2 after `e`, 6 after `i`, 4 after `e`, 0 after `i`, and 8 after `o`. The state 0 first appears at position 0 and again at position 4, so the stretch from there is `eiei`, of length 4. No other state repeats, so the answer is 4.
