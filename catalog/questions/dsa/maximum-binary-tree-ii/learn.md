## Pattern

Walk down one edge of a tree, and put the new node above the first smaller one.

## Key insight

The new number is last in the list, so it is never on the left of an earlier number. Only the right edge of the tree can change. The new number takes the place of the first smaller node there, and that node becomes its left child with everything under it.

## Questions that lead there

1. Show `question`. How was this tree made from a list, and which numbers came before 9?
2. We don't have the list. Can you read it back from the tree? Show `read-back`, then step through it.
3. Now add 6 at the end and build the tree again. Show `rebuild`, then step through it. Which pieces hold the 6?
4. What do the blue nodes tell you about the work we did?
5. Can 6 ever be on the left of an earlier number? So which nodes can it land near?
6. Compare 6 with 9. Which must be above, and on which side does 6 go?
7. What happens when 6 meets 5? Where do 5, 1 and 3 go? Show `walk`, then step through it.
8. What if every node on that edge is larger than the new number? Show `off-the-end`.
9. What if the root itself is smaller? What does the function return?

## Traps

- **Stopping under the root.** The new number goes straight under the root, above a larger node. Ask: "Is every node larger than all the nodes below it?" Let them run `example-3`.
- **Hanging the smaller node on the right.** Ask: "Which came first in the list, the smaller node or the new number?" Let them run `example-2`.
- **Losing the subtree.** The new node is made with no children, so the smaller node and all under it vanish. Ask them to count the nodes after `five-moves-down`.
- **Forgetting the new root.** When the root is smaller than the new number, the returned node is a new one. Let them run `example-1`.

## Prerequisites

- Binary trees: root, left child, right child, subtree.
- Recursion that returns a node for the caller to store.
- How a maximum tree is built from a list.
