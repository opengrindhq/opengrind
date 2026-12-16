## Pattern

Walking a list once while rewiring each link as you pass it.

## Key insight

A node's link is the only way forward, so save the next node before you change anything. After that, the node can point backwards safely, and the walk continues from the saved node.

## Questions that lead there

1. Show `question`. Which node must end up at the front, and what should the old first node point at?
2. If you just swapped values, what would it cost, and what did the task ask you to change?
3. Turn the first node's link right now. What can you still reach? Show `save-first` up to the lost nodes.
4. What did you need to save first? Show the rest of `save-first`.
5. What two places do you keep as you walk? Show `flip`, then step through it: save, turn, move on.
6. After each pass, what do you get by following links from `previous`? And from `current`? Point at the list under the nodes in `flip`.
7. When the walk ends, which name is on the new first node? Show `old-head` if they return the head.

## Traps

- **Returning the old head.** Ask: "Where does the old first node point after the first pass?" Show the old-head picture, then let them run `returned-head-trap`.
- **Losing the rest of the list.** Ask what happens to the next node if you point the current one backwards first. Show the upper line of the save-first picture, then let them run `two-nodes`.
- **Forgetting the empty list.** Ask what the walk does before its first step. Let them run `empty`.

## Prerequisites

- A linked list is nodes that each hold a value and a link to the next node.
- Using variables that hold a node, and moving them along the list.
