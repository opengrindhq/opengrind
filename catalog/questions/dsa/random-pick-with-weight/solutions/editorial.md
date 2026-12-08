## Scan the weights on every pick

Pick a random whole number from 1 to the total weight. Walk through the weights in order, subtracting each one from the number. The first index where the number does not go past its weight is the pick.

Index `i` owns exactly `w[i]` of the numbers from 1 to the total, so each index is picked with the right probability. The walk costs O(n) per pick, and the object keeps the weights, so the space is O(n). It is correct, but with 10,000 weights and 10,000 picks it can take up to 10^8 steps in all.

## Running totals and a binary search

Build the running totals once. For `w = [2, 5, 3]` they are `2, 7, 10`. Index 0 owns the numbers 1 to 2, index 1 owns 3 to 7, and index 2 owns 8 to 10. Each index owns a stretch as long as its weight.

A pick draws a random number `r` from 1 to 10, then finds the first running total that is at least `r`. Here `r = 2` gives index 0, `r = 3` gives index 1, and `r = 8` gives index 2. Binary search finds that position in a few steps.

Building the totals takes O(n) time and O(n) space. Each pick is O(log n) time. The stretches are exact, so the probabilities come out right.

Use a search that returns the first total at least `r`, so a number equal to a total stays with the index that owns it.
