## Pattern

Walking a list once while rewiring each link as you pass it.

## Key insight

A node's old link is the only way forward, so save it before you change anything. After that, the node can point backwards safely, and the walk continues from the saved link.

## Questions that lead there

1. What does the new front of the list look like? Which node is it?
2. If you change one node's link, which other link did you need first?
3. How many nodes do you touch, and how often?
4. What is left over when the walk ends, and what does that tell you about what to return?

## Traps

- **Returning the old head.** Ask: "Which node has no link after the flip?" Let them run `returned-head-trap`.
- **Losing the rest of the list.** Ask what happens to the next node if you point the current one backwards first. Let them run `two-nodes`.
- **Forgetting the empty list.** Ask what the walk does before its first step. Let them run `empty`.

## Prerequisites

- A linked list is nodes that each hold a value and a link to the next node.
- Using variables that hold a node, and moving them along the list.
