## Pattern

Turn a search tree into a sorted row once, then answer each range with two binary searches.

## Key insight

Reading the left side, then the node, then the right side gives the values from smallest to largest. In that row, every range is one block. Its size is the count at or below the high end, minus the count below the low end.

## Questions that lead there

1. Show `question`. Which nodes lie from 3 to 8? Do the two ends count?
2. How would you answer one query with no cleverness? Show `scan`, then step through it. What does the second query do again?
3. How many checks is that for 100,000 nodes and 100,000 queries?
4. You could skip parts of the tree that are out of range. What if the range covers nearly everything, or the tree is one long chain?
5. Suppose the values were laid out from smallest to largest. Where would the values inside a range be?
6. Where in the tree is the smallest value? Which one comes after it? Show `smallest-first`, then step through it.
7. Why is no sort needed at the end?
8. The range is 6 to 8, and the middle value is 10. What do you know about everything after it? Show `halve`, then step through the first search.
9. The second search must count a value equal to the high end. Which sign changes? Step through the rest of `halve`.
10. How do the two counts give the answer? Show `each-query`, then step through it.
11. What do the two counts look like when no node is inside the range?

## Traps

- **Skipping everything under a node outside the range.** Ask: "The root is outside. Can a node below it still be inside?" Let them run `root-outside-trap`.
- **The same search for both ends.** Counting only values below the high end leaves out a node equal to it. Let them run `single-hit`.
- **Walking the tree again for every query.** Skipping parts of the tree doesn't save it when the ranges are wide. It gives right answers but is far too slow on `random-bst`.
- **Reading the tree with recursion.** Ask how many calls are open at once on a chain of 100,000 nodes. A list used as the stack avoids it.

## Prerequisites

- The order of a binary search tree: smaller on the left, larger on the right.
- Binary search on a sorted list.
- A stack: the last item put on is the first taken off.
