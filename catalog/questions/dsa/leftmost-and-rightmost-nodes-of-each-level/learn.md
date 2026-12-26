## Pattern

Visit a tree level by level, holding each level as a list in left-to-right order, and read what you need from that list.

## Key insight

Every node below the root is a child of a node one level up. So if one level is in order, gathering its children in that order gives the next level in order. The leftmost and rightmost nodes are then the first and last entries of each list.

## Questions that lead there

1. Show `question`, the tree first. Which nodes are on the same level? Which two stand at the ends of level 3, and do they share a parent?
2. Suppose you walk the whole tree again for every level. On a chain of 100,000 nodes, how many visits is that? What work is repeated?
3. If you hold every node of one level, left to right, which ones do you write?
4. Where are the nodes of the next level? In what order must you gather them so the new list is in order too?
5. Show `levels`, then step through it. Why do the children of 2 go in before the children of 9?
6. When a level holds one node, what must happen, and how can the code tell?
7. Show `equal-values`, then step through it. The first level comes out right. Why does the second go wrong?
8. Show `smallest-largest`, then step through it. What does this version look at, and what should it look at?
9. How many nodes are held at once, and which shape of tree makes that largest?

## Traps

- **Writing a lone node twice.** Ask: "Which node is first in a list of one, and which is last?" Let them run `single-node`, and then `negative-chain`, where every level holds one node.
- **Comparing the two values.** Ask: "Are the two ends the same node, or do they just hold the same number?" Let them run `zero-values`.
- **Taking the smallest and largest values.** Ask: "Must the node on the left hold the smaller value?" Let them run `reversed-pair`.
- **Gathering the right child first.** Ask: "Which end does the first entry of your list stand for now?" Let them run `two-children`, where it gives `[1, 3, 2]`.
- **Empty trees.** Ask what the answer is with no nodes. Let them run `example-3`.

## Prerequisites

- Binary trees: a node, its left and right children, and its level.
- Building one list while going through another.
- Reading a tree written as a list from the top down, with `null` for a missing child.
