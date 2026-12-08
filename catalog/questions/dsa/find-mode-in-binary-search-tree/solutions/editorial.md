## Count values in a map

Walk the tree once and add each value to a map of counts. Then keep every value whose count is the largest. This is O(n) time and O(n) space for the map. It ignores the tree's ordering, so it works for any tree of numbers.

## Walk in order and count runs

A binary search tree has a useful property. Read in order (left subtree, node, right subtree), its values come out sorted. Copies of a value then sit next to each other.

So walk the tree in order and count each run of equal values as it passes. Keep the modes as a list. When a run beats the best run so far, the list restarts with that value. When a run ties the best, add its value to the list. Time O(n). The only extra space is the walk's stack, O(h) for a tree of height h.

Walkthrough on `[5, 3, 5, 3, null, null, null]`. The values in order are 3, 3, 5, 5.

- First 3: a run of 1 beats 0, so the modes are [3] and the best is 1.
- Second 3: a run of 2 beats 1, so the modes are [3] and the best is 2.
- First 5: a run of 1 is below 2, so nothing changes.
- Second 5: a run of 2 ties 2, so the modes are [3, 5].

The answer is [3, 5].
