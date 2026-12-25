## Pattern

Depth-first walk of a tree that uses a rule about its values to skip whole parts, also called pruning.

## Key insight

Every parent holds the smaller of its two children, so nothing below a node is smaller than the node itself. The root holds the smallest value. Once the walk meets a bigger value, nothing below it can be a better answer. So the answer is the smallest of the first bigger values, one on each path.

## Questions that lead there

1. Show `question`. Where is the smallest value, and how do you know?
2. The smallest value repeats. So what exactly are we looking for?
3. How would you find it without using the rule about parents and children? Show `visit-all`, then step through it.
4. After 5 was found, what did the visits to its children change?
5. A parent holds the smaller of its two children. What does that say about every value below a 5?
6. So when the walk meets a value bigger than the root's, is there any reason to look below it?
7. And when a node holds the same value as the root? Could the answer be below it?
8. Put the two cases together. Show `stop-at-bigger`, then step through it.
9. The walk met 5 before 3. Why couldn't it return 5 straight away?
10. On which tree does this still visit every node?

## Traps

- **Looking only at the root's children.** Ask what happens when both children hold the root's value. Let them run `equal-children-deeper`.
- **Searching only one branch.** Ask which branch can hold the answer. Let them run `two-level-typical`.
- **Returning the first bigger value.** Ask whether another path could hold a smaller one. Let them run `example-4`.
- **Counting a repeat as the second value.** Ask whether a second copy of the smallest value counts. Let them run `all-equal-small`.
- **Using the largest integer for "none found".** Ask whether a node could hold that value. Let them run `value-limits-pair`.

## Prerequisites

- Walking a binary tree from the root, with a stack or with recursion.
- Keeping the smallest value seen so far in one pass.
