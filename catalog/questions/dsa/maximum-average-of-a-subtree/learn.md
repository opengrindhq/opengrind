## Pattern

A post-order walk: finish the children first, and keep two numbers about each finished subtree.

## Key insight

A subtree's total is the node's value plus its children's totals. Its count is one plus their counts. So two numbers from each child give the parent its average, and no subtree is added up twice.

## Questions that lead there

1. Show `question`. How many subtrees does this tree have? Which nodes are in the one under 12?
2. What is the average of a subtree with one node?
3. How would you find the largest average with no cleverness at all? Show `each-subtree`, then step through it.
4. How many times was D read, and for which tops? What would a chain of 100,000 nodes cost?
5. While adding up A's subtree, which smaller totals did we pass and throw away?
6. What if each node kept only its average? Show `average-only`, then step through it. Why does it go wrong at A and not at B?
7. So which two numbers should a node keep?
8. Which must be finished first, a node or its children?
9. How can we get such an order without recursion? Show `parents-first`, then step through it. What do you see when you read the order from right to left?
10. Show `keep-totals`, then step through it. Predict B, C and A before each step.
11. B's average is not the largest. Why does B still keep its two numbers?

## Traps

- **Averaging the averages.** Ask how many nodes each number stands for. Let them run `example-4`.
- **Skipping single nodes.** Ask whether a node with no children is a subtree. Let them run `leaf-beats-root`.
- **Starting the best average at 0.** Ask what happens when every value is negative. Let them run `lone-negative`.
- **Dropping the part after the point.** Ask what 28 divided by 3 should give. Let them run `best-inside-subtree`.
- **Dividing by the node and its children only.** Ask how many values went into the total. Let them run `all-equal-tree`.
- **Adding up each subtree again.** Ask how many values a long chain makes them read. Let them run `deep-chain`.

## Prerequisites

- Walking a binary tree with a stack, or with recursion.
- Looking up a value saved for a node, with a hash map.
- Division that keeps the part after the point.
