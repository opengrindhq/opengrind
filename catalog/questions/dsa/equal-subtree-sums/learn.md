## Pattern

Post-order work on a tree: finish both children first, then let the parent combine their results.

## Key insight

A subtree's sum is the left sum, plus the right sum, plus the node's own value. If each child stores its sum, the parent tests itself with two reads.

## Questions that lead there

1. Show `question`. Pick the 2 that has two children. What does each of its sides sum to?
2. Now the leaf that holds 0. What is on its left, and what does nothing add up to?
3. How would you test every node with no cleverness at all? Show `each-side`, then step through it.
4. Look down columns D, E and F. Which values were read more than once, and why?
5. When B has been tested, what do we know about its whole subtree that A could use?
6. So what should each node store for its parent? Can it be worked out from the two children's sums?
7. Which nodes must be done before A? How could we get an order like that for the whole tree?
8. Show `parents-first`, then step through it. What do you get if you read the list backwards?
9. Show `store-sums`, then step through it. C fails its test. Why does it still store a sum?

## Traps

- **Comparing with the two children's values.** Ask: "If the child has nodes below it, do they belong to that side too?" Let them run `zero-sum-sides`.
- **Skipping leaves.** Ask what a leaf's two sides add up to. Let them run `zero-five`.
- **Adding the node's own value before the test.** A side doesn't include the node. Let them run `value-limits-twins`.
- **Testing the two sides together.** Left plus right equal to the value is a different rule. Let them run `negative-twins`.
- **Storing a sum only when the node passes.** Ask what A reads from C. Let them run `example-4`.

## Prerequisites

- Binary trees: root, child, leaf, subtree.
- Visiting every node of a tree, with recursion or with a stack.
- A hash map, to look up a node's stored sum.
