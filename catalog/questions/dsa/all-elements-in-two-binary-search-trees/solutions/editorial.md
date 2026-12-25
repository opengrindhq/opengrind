## Collect every value, then sort

The two trees overlap. The next value of the answer may be in either one, at any depth.

The simplest way ignores the trees' order. Visit every node in any order, add its value to one list, and sort that list at the end. The picture below does this on the first example. Watch how jumbled the list is before the sort.

<figure data-figure="collect-then-sort"></figure>

This is right for trees of any shape. With `n` and `m` nodes in the two trees, it takes O((n + m) log(n + m)) time and O(n + m) space. For two full trees that is 10,000 values, and the sort needs roughly 130,000 comparisons. That is still fast, so this is a fair first answer.

But the sort works out an order the trees already had.

## Walk each tree in order, then merge

Each tree can hand us its values already sorted, and two sorted lists join in one pass with no sort.

### Reading a tree smallest first

At any node, everything on the left is smaller and everything on the right is larger. So add the whole left side, then the node, then the whole right side. Do the same at every node, and the values come out from smallest to largest. This is called an in-order walk.

A node has to wait until its left side is done. The waiting nodes go on a stack, where the last one put on is the first taken off. In the picture below, watch the first tree's root. It goes on `stack` first and comes off only when its whole left side is added.

<figure data-figure="walk-each-tree"></figure>

### Merging the two lists

Call a list's first value not taken yet its front. The values behind a front are larger than it. So the smallest value left is always one of the two fronts. Add the smaller front to the answer, move that list on, and compare again.

<figure data-figure="merge-fronts"></figure>

When one list is used up, the leftover values of the other are already sorted. None of them is smaller than what we have added, so copy them across. In both merge pictures the first list is used up first. If the second is, the leftover values of the first are copied instead.

When the fronts are equal, the value is in both trees. The code takes the one from the first tree. The other stays in front and is taken later, so both copies are kept.

<figure data-figure="equal-fronts"></figure>

An empty tree needs no extra code. Its walk gives an empty list, so there is nothing to compare, and the other list is copied whole.

### The traps

Joining the two lists end to end skips the merge. On `interleaved`, the joined list runs 1 to 7 and then drops back to 2.

Stopping when one list is used up loses the leftover values of the other. On `tail-left-over`, the 9 would be missing.

Collecting the values in a set loses copies. On `one-node-each`, both trees hold 1. The answer is 1, 1, but a set gives a single 1.

A recursive walk makes one open call for each level. In `large-chains`, each tree is a chain 5000 nodes deep, which is past Python's usual recursion limit. The stack in our own code has no such limit.

### The cost

Each node goes on the stack once and comes off once. The merge adds each value once, with at most one comparison for each. So the time is O(n + m): the `log` factor of the sort is gone. For 10,000 values, the merge needs fewer than 10,000 comparisons.

The space is still O(n + m), for the two lists and the answer. The saving is in time only.
