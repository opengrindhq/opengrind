## Walk back and swap with a random earlier spot

Keep two copies of the array: the original, and a working copy that shuffle changes. `reset` copies the original back over the working copy and returns it.

To shuffle, start at the last index and walk down to index 1. At each index `i`, pick a random index `j` from 0 to `i` inclusive, and swap the values at `i` and `j`. Once index `i` is fixed, the values left to choose from are exactly the ones at indices 0 to `i - 1`, so each step places one value evenly from the values still free. Every order comes out with the same chance, 1 in n!.

Each shuffle does n - 1 swaps: O(n) time. `reset` copies n values: O(n) time. Space is O(n) for the two copies.

Walk through `[4, 8, 15]`. Start with index 2. Suppose the random index is 0: swap positions 2 and 0, giving `[15, 8, 4]`. Index 1 is next. Suppose the random index is 1: it stays, giving `[15, 8, 4]`. Index 0 is never swapped. The result is `[15, 8, 4]`, one of the six equally likely orders.

A pick from the full range at every index, instead of 0 to `i`, does not give equal chances, so the range must shrink each step.
