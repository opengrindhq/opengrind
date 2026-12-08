## Pattern

One search down the tree from the root to the key, keeping the nearest value seen on each side.

## Key insight

Going left past a node means that node is bigger than the key, so it may be the successor. Going right means it is smaller, so it may be the predecessor. The last such node on the path is the answer, unless the key has a subtree on that side. A subtree holds values closer to the key, so it wins.

## Questions that lead there

1. In sorted order, what sits just below the key? Where could that value be in the tree?
2. If the key has a left child, which values are below it? Can you find the largest one quickly?
3. If the key has no left child, which node on the path from the root could be the predecessor?
4. When you go left at a node, is that node bigger or smaller than the key?
5. Which node on the path is the last one where you turned right? What does that tell you?
6. What do you do with the key's right subtree when you want the successor?

## Traps

- **Looking only inside the key's own subtrees.** Ask: "If the key is a leaf, where is its neighbour?" Let them run `leaf-key-trap`.
- **Checking only the parent.** Ask: "Can the neighbour sit above the parent?" Let them run `ancestor-trap`.

## Prerequisites

- Binary trees and their left and right children.
- The ordering rule of a binary search tree.
