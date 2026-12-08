## Pattern

Walk two trees together, one matched spot at a time.

## Key insight

The node at a spot in the merged tree depends only on the nodes at that spot in the two inputs. Once one spot is combined, its children are the same problem one level down, so the same step repeats on each side.

## Questions that lead there

1. If one tree is empty, what should the answer be?
2. Take the two roots. What must the root of the merged tree be?
3. Once the roots are placed, what decides the left child of the merged root?
4. Is the left child problem any different from the root problem?
5. So what is the one step you repeat, and where does it stop?

## Traps

- **Returning the first tree when the second is empty.** Ask: "What happens when only the second tree has nodes?" Let them run `first-empty-tree`.
- **Keeping only one side of the right children.** Ask: "What if both trees have a right child at the same spot?" Let them run `skewed-right`.

## Prerequisites

- Binary trees and their level-order form.
- Writing a function that calls itself on smaller trees.
