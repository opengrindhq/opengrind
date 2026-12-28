## Pattern

Search a binary search tree by its order, then repair the few links around the node that goes.

## Key insight

A node with two children can be replaced by the next larger value, the smallest on its right side. It fits between the two sides. It has no left child, so taking it out of its old place is the easy case.

## Questions that lead there

1. Show `question`. How did 4 end up under 3?
2. Could you leave the target out of the list and build the tree from the rest? Show `shortcut`, then step through it.
3. Where does each new value stop? Show `each-insert`, then step through it. Does any older node ever move?
4. How do you find the target without looking at every node?
5. If it has no children, which link has to change? What if it has one child? Show `no-child`, then step through it.
6. With two children, what must be true of the value that takes the place?
7. Where is that value in the tree? Show `right-child-rises`, then step through it. Why does its right link stay as it is?
8. What if that value sits deeper and has a child of its own? Show `four-links`, then step through it.
9. How many links change in a tree of 2,000 nodes?
10. To write the left side before the right, which child do you push first? Show `read-out`, then step through it.

## Traps

- **Building again without the target.** Ask whether the tree keeps its shape. Let them run `drop-trap`.
- **Always giving the value that moves up the target's right child.** Ask what happens when it is that child. Let them run `example-1`: the listing never ends.
- **Losing the child of the value that moves up.** Ask who holds 12 once 11 has left. Let them run `example-4`.
- **Returning the old root when the root itself goes.** Ask what the parent is in that case. Let them run `root-one-child`.
- **Leaving the parent's link to a removed leaf.** Ask what the parent still points to. Let them run `leaf-removed`.

## Prerequisites

- Binary search trees: smaller values on the left, larger ones on the right.
- Changing links between nodes.
- A stack: the last item put on is the first taken off.
