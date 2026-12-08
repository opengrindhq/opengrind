## Pattern

Turn the tree into a network by giving every node a parent link, then measure distances outward from one node, one ring at a time.

## Key insight

Once a node can reach its parent, the target sits in the middle of a network of links. Rings of equal distance are visited in order, so the first ring with a leaf is the nearest. Every leaf on that ring is equally near, so only the smallest value there matters.

## Questions that lead there

1. From the target, which leaves can you reach by going only down? Which ones need a step up first?
2. Can you reach a parent from a node that stores only child links? What extra link would you add?
3. If you could walk from the target in every direction, which nodes are one edge away? Which are two?
4. Once a ring holds a leaf, is there any reason to look at the rings after it?
5. Two leaves sit on the same ring. How does the rule pick one?

## Traps

- **Going down only.** Let them run `climb-trap`: a leaf above the target can be nearer.
- **Taking the first leaf the search meets.** Let them run `tie-order-trap`: the equal leaves are not all the same value.
- **Forgetting the target can be a leaf.** Let them run `lone-node`: the answer is the target itself.

## Prerequisites

- Binary trees with a left and a right child link.
- A queue, and visiting nodes in the order they were added.
- Distance counted in edges.
