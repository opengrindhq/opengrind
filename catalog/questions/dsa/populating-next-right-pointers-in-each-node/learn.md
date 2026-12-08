## Pattern

Work one depth at a time, using the links already made on the depth above to link the depth below.

## Key insight

In a perfect tree, the next pointers on one depth tell you the order of the depth below. So each depth can be linked without keeping a list of its nodes.

## Questions that lead there

1. How would you gather every node on one depth into a list? What does that cost in memory?
2. Once one depth is chained, what do its next pointers tell you about the depth below?
3. Which children sit next to each other, and which pairs sit next to each other only because of their parents?
4. How do you link the right child of one parent to the left child of the next parent?
5. Where does the walk along one depth start, and where does it move to next?

## Traps

- **Linking only the children of the same parent.** Let them run `cross-parent`.
- **Pointing the right child at the next parent.** Ask which depth that pointer lands on. Let them run `cross-parent`.
- **Stopping the walk too early.** Ask what happens to the depths below the first one. Let them run `fifteen-ordered`.

## Prerequisites

- Breadth-first traversal of a tree.
- Following next pointers through a linked structure.
