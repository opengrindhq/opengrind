## Pattern

A walk up a tree from its leaves, where each node stores one number and its parent reuses it.

## Key insight

Each child has a price: the smaller of cutting its edge and clearing the leaves below it. A leaf can't be cleared from below, so its edge is always cut. A node's cost is the sum of its children's prices.

## Questions that lead there

1. Show `question`. Which leaves have to go? What are the different ways to get rid of the leaf 2, and what does each cost?
2. Look at the 3 and its two leaves. Is it cheaper to cut above the 3, or to cut the leaves one by one?
3. If you tried every set of cuts, how many sets would a tree of n nodes have?
4. Take one child of a node. What are the only two things you can do about its edge?
5. If you keep the edge, what do you still have to pay for? Who can tell you that number?
6. What does it cost to keep the edge above a leaf? Can any cut below it help?
7. A node has two children, each with its price. Do you take the smaller price, or add them? Why?
8. So which must be settled first, a node or its children? Show `list-nodes`, then step through it. What is always true of a node and its parent in that list?
9. Which way should you read that list? Show `price-children`, then step through it. Why is the 4 cut, but the 10 kept?
10. Where did the 6 for clearing below the 10 come from?
11. What happens if a leaf is priced like any other child? Show `free-leaves`.

## Traps

- **Letting a leaf keep its edge for free.** Nothing hangs below a leaf, so its cost below looks like 0. Ask whether the leaf is still connected. Let them run `leaf-trap`.
- **Paying only for the cheapest child.** Ask what happens to the other child. Let them run `sibling-leaves`.
- **Always cutting the leaves, never higher up.** Ask what one cut above several leaves would cost. Let them run `cheap-internal`.
- **Always cutting just under the root.** Ask whether clearing lower down could be cheaper. Let them run `cut-leaves-cheaper`.
- **Offering the root's own value as a choice.** The root has no edge above it. Let them run `example-4`.
- **Settling a parent before its children.** The costs below are then missing or still 0. Ask which way the list must be read. Let them run `mixed-depth`.

## Prerequisites

- Binary tree nodes with a left and a right child, either of which may be missing.
- What a leaf is: a node with no children.
- A stack, for walking a tree without recursion.
