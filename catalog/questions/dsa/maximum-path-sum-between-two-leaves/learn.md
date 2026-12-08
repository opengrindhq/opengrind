## Pattern

Tree recursion where each node reports one value up to its parent. The answer is combined at the node where two branches meet.

## Key insight

Every path between two leaves has one highest node. The path uses the best downward run from each side of that node. So the best path with a given node on top is those two runs plus the node itself, and one walk over the tree finds it for every node.

## Questions that lead there

1. Which two leaves give the biggest path, and where do their paths meet?
2. How many branches can meet at one node, and which nodes have two?
3. If you fix the highest node, what do you still need to know about each side?
4. What is the largest downward total from a node, and what does a leaf report?
5. What should a node pass up to its parent, when only one side can continue the path?
6. What happens to the answer when the tree has only one leaf?

## Traps

- **Only paths through the root.** Ask whether the best path must reach the root. Let them run `answer-avoids-root`.
- **Forgetting the one-leaf case.** Ask what the answer should be when there is no second leaf to pair with. Let them run `one-leaf-chain`.

## Prerequisites

- Recursion over binary trees.
- Taking a maximum of values returned by two calls.
