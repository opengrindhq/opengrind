## Pattern

Rebuild a search tree from its level-order list by filling its slots in the same order.

## Key insight

The front slot comes first in level order, so if it held a node, that node would be the next value listed. When the next value is outside the slot's range, the slot is empty and can be dropped for good.

## Questions that lead there

1. Show `question`. Which value is the root? The list has four values: how can you tell that 5 is under 9 and not under 30?
2. Insert each value by walking down from the root. What does that cost when the tree is one long chain?
3. After 5 is placed in `[5, 3, 8, 6]`, where may the next value go? Call each such place a slot.
4. What values may the slot on the right of 3 hold? Which nodes above it decide that? Show `parent-check`, then step through it.
5. When a node takes a slot, what happens to that slot's range?
6. In which order should the slots wait, so that they match the order of the list?
7. The value 6 doesn't fit the front slot. Could a later value fit there? Show `fill-slots`, then step through it.
8. Why can't 6 fit two slots at once?
9. The tree is built. In which order do you read it to get sorted values? Show `read-back`, then step through it.

## Traps

- **Checking only the parent.** Ask what keeps 6 from going on the right of 3. Let them run `parent-only-trap`.
- **Placing children by index, as a heap does.** Ask what happens to the indexes when a child is missing. Let them run `heap-trap`.
- **A first range that is too tight.** Ask whether 0 fits a range that starts at 0 when both ends are left out. Let them run `single-zero`, then `max-value-root`.
- **Reading the tree with recursion.** Ask how deep the calls go when every node has only a left child. It passes the tests here, but it can overflow where call depth is limited, as in Python by default.

## Prerequisites

- Binary search tree order: smaller values left, larger values right.
- Level order and inorder walks of a tree.
- A queue (first in, first out) and a stack (last in, first out).
