## Pattern

A tree walk that uses a rule about the values to stop early.

## Key insight

Every parent holds the smaller of its two children, so the root holds the smallest value and every node holds the smallest value of its own subtree. A node with a bigger value therefore has only bigger values below it. The walk only needs the first bigger value on each path, and the answer is the smallest of those.

## Questions that lead there

1. Where is the smallest value in this tree, and how do you know?
2. If a node holds the root's value, could the answer be below it? If a node holds a bigger value, could the answer be below it?
3. Once a node holds a bigger value, what can you say about every value under it?
4. So which nodes must you still visit, and which can you leave alone?

## Traps

- **Looking only at the root's children.** Ask what happens when both children hold the root's value. Let them run `equal-children-deeper`.
- **Searching only one branch.** Ask which branch can hold the answer. Let them run `two-level-typical`.
- **Counting repeated values as a second value.** Ask whether a value that repeats is a second value. Let them run `all-equal-small`.

## Prerequisites

- Walking a binary tree from the root with a stack or recursion.
- Reading a parent-equals-minimum rule and what it implies for the subtrees.
