## Pattern

Post-order tree traversal aggregating subtree properties at their lowest common ancestor.

## Key insight

The shortest path connecting any pair of leaves consists of edges going up to their lowest common ancestor and down to the other leaf. A node acting as this ancestor can combine leaf distances from its left and right subtrees in O(distance²) time, avoiding repeated global searches.

## Questions that lead there

1. Where do the paths from two leaves in different subtrees intersect?
2. If you know the distances from a node to all leaves in its left subtree and right subtree, how quickly can you count valid leaf pairs that cross through this node?
3. What distance information does this node need to pass to its parent?
4. What is the maximum distance worth preserving as you move up the tree?

## Traps

- **Off-by-one on boundary distance.** The problem allows shortest paths of length at most distance (inclusive), so using a strict inequality misses pairs that exactly match the threshold. Check `exact-distance-trap`.
- **Assuming leaves must share an immediate parent.** Pairs of leaves can be cousins separated by multiple levels as long as their total distance is within the limit. Check `cousin-leaves-trap`.
- **Distance limit of 1.** Because two distinct leaves are at least 2 edges apart (1 edge up to parent, 1 edge down to sibling), distance 1 can never yield any pairs. Check `distance-one-limit`.

## Prerequisites

- Binary tree traversals (post-order DFS).
- Graph representations and tree properties (lowest common ancestor).
