## Pattern

Build a tree from its links, with one node for each value and the root found by what is left over.

## Key insight

Each value names exactly one node, so a map from value to node makes every link a lookup. The root is the only value that never appears as a child, so it can be found after the pass with no search.

## Questions that lead there

1. Which node in the tree has no parent? How could you tell from the list alone?
2. If a value appears in several descriptions, should it be the same node each time?
3. How long does it take to find a node by scanning the list of nodes you have made so far?
4. Which first item of the list could be a child somewhere else?
5. What does is_left of 1 mean for the link you add?

## Traps

- **First parent as the root.** Ask: "Can the first parent in the list be a child in a later description?" Let them run `root-listed-last`.
- **Sides swapped.** Ask: "Which value of is_left means a left child?" Let them run `swapped-sides-trap`.

## Prerequisites

- Binary trees, and left and right children.
- Maps and sets, with constant-time lookup.
