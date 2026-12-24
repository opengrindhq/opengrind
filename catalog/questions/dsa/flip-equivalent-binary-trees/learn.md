## Pattern

Walk two trees together, one pair of nodes at a time, and decide at each pair which child goes with which.

## Key insight

A flip changes the order of a node's children, never which children it has. No value repeats in a tree, so each child has at most one possible partner in the other tree: the child with the same value. The children line up straight, or swapped, or the answer is false.

## Questions that lead there

1. Show `question`. Which nodes need a flip here? How did you spot them?
2. What does a flip change about a node, and what does it leave alone?
3. If only the order of children can change, how could you make the order stop mattering? Show `sort-children`, then step through it.
4. Where does a lone child go in the sorted order, and why must both trees use the same rule?
5. Could we decide without building anything? If the two roots hold different values, what can you say?
6. No value repeats in a tree. How many children in the second tree can match a given child of the first?
7. So at a pair of nodes, when do the children line up straight, and when swapped? Show `line-up`, then step through it.
8. What if neither works? Show `no-partner`, then step through it.
9. How many pairs can there be, and how deep can the calls go?

## Traps

- **Never swapping.** Ask: "What if one flip at the root is all it takes?" Let them run `swapped-children`.
- **Comparing only the values.** Ask: "Can the same values sit in different shapes?" Let them run `same-values-other-shape`.
- **One order for the whole tree.** Comparing the trees as they stand, then as full mirror images, misses a flip at one node. Let them run `inner-flip-only`.
- **Reading a missing child's value.** Ask what the code does when one node has a child and its partner has none. Let them run `example-2`.

## Prerequisites

- Binary trees: nodes, left and right children, and missing children.
- Recursion: a function that calls itself on a smaller input and stops at an empty one.
- Comparing two trees node by node, as in checking whether two trees are the same.
