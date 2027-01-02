## Pattern

Work out every node from its two children, children first. Each node keeps one number for its parent to read.

## Key insight

A subtree with two children is perfect when both children are perfect and have equal heights. So one height per node is enough, with -1 for a subtree that is not perfect. No subtree is walked twice.

## Questions that lead there

1. Show `question`. Which nodes have a perfect subtree? What are the sizes, and what is the second largest?
2. Is a leaf on its own a perfect subtree? What is its size?
3. How would you check one subtree with no cleverness at all? What would doing that for every node cost on a long chain?
4. Suppose both children of a node are perfect. When is the node perfect too? Show `rule`, then step through it, and predict the top number before each step.
5. What should a node pass up when its subtree is not perfect? Why can't the node above it ever be perfect?
6. Could we compare sizes instead of heights? Show `equal-sizes`, then step through it. Where does it first go wrong, and why not earlier?
7. Which must be decided first, a node or its children? How could a list of the nodes give us that order?
8. Show `walk`, then step through it. Predict the height of nodes 6, 2 and 4 before each step.
9. A perfect subtree has height 3. How many nodes does it have, without counting them?
10. The sizes are collected. How do you get the k-th largest, and what if there are fewer than k?

## Traps

- **Comparing sizes.** Ask whether two subtrees of the same size must have the same shape. Let them run `equal-size-sides`.
- **Letting two -1 heights match.** Ask what the root gets when neither child is perfect. Let them run `two-leaves-only`.
- **Taking any node with two children as perfect.** Ask what else has to be true of those two children. Let them run `mixed-six-nodes`.
- **Accepting a node with one child.** Ask how many children a node above the leaves needs. Let them run `left-chain-four`.
- **Reading one place too far in the sorted sizes.** Ask where the largest one sits in a list that starts at 0. Let them run `top-values`.
- **Dropping repeated sizes.** Ask how often a size is written when two subtrees share it. Let them run `full-seven-k-three`.
- **Forgetting that there may be fewer than k.** Ask what a single node gives when k is 2. Let them run `single-node-k-two`.

## Prerequisites

- Walking a binary tree level by level with a list.
- Looking up a value saved for a node, with a hash map.
- Sorting a list from largest to smallest.
