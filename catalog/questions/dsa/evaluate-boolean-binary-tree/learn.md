## Pattern

Combine answers from the bottom of a tree up to the root, where each node's answer depends only on its two children.

## Key insight

A node's answer is known once its children's answers are known, and a leaf's answer is its own value. So the root's answer can be built from the bottom up, and each node is looked at once.

## Questions that lead there

1. What is the answer of a single leaf? Does it need anything else?
2. A node with value 2 combines two children. When is that result true?
3. For an AND node, does the right child still matter if the left child is false?
4. Which nodes can you answer first, and which need other nodes first?
5. If you already have the answers of both children, what is left to do at the node?

## Traps

- **Stopping at the left child.** Ask: "For an AND node, can a true left child settle the answer?" Let them run `and-left-true-right-false`.
- **Treating an inner child as true.** Ask what the value 3 on a child tells you about that child's answer. Let them run `inner-node-trap`.
- **Forgetting the leaf case.** A single node is a leaf, so its own value is the answer. Let them run `lone-false`.

## Prerequisites

- Binary trees: a node's left and right child.
- Boolean AND and OR.
