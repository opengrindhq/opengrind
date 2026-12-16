## Pattern

Walking a list once while rewiring each link as you pass it.

## Key insight

A node's link is the only way forward, so save the next node before you change anything. After that, the node can point backwards safely, and the walk continues from the saved node.

## Questions that lead there

1. Show `question`. Which node must end up at the front, and what should the old first node point at?
2. If you just swapped values, what would it cost, and what did the task ask you to change?
3. If you change one node's link, what did you need to save first?
4. What two places do you keep as you walk? Show `flip`, then step through it.
5. When the walk ends, which node is at the front? Show `old-head` if they return the head.

## Traps

- **Returning the old head.** Ask: "Which node has no link after the walk?" Show the old-head picture, then let them run `returned-head-trap`.
- **Losing the rest of the list.** Ask what happens to the next node if you point the current one backwards first. Let them run `two-nodes`.
- **Forgetting the empty list.** Ask what the walk does before its first step. Let them run `empty`.

## Prerequisites

- A linked list is nodes that each hold a value and a link to the next node.
- Using variables that hold a node, and moving them along the list.
