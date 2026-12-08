## Walk the list on every call

Each call counts the nodes, picks a random position, and walks from the head to that position. Every node has the same chance, so the answers are fair.

The cost is O(n) per call. A list of 10,000 nodes with 10,000 calls means about 10^8 steps in total. That is far more work than the copy below, though the limits are small enough that it may still pass.

## Copy the values once, pick an index

When the object is built, walk the list once and copy each value into an array. A call then picks a random index from zero to the length minus one, and returns the value at that index. Every position has the same chance, so every node does too.

The constructor costs O(n) time and O(n) space. Each call costs O(1) time.

Walk through the list `[4, 8, 15]`. The array is `[4, 8, 15]`. A call picks index 0, 1 or 2, so each value comes back with probability one in three.

The checker in this question tests the rules the answers must follow: each answer is a value from the list, and on a short list with many calls every value appears. A solution can't be checked for exact probabilities from one run, so the even spread comes from the method, not from the tests.
