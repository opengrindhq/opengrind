## Pattern

Walking a list once while turning each link around as you pass it.

## Key insight

A node's old link is the only way to reach the rest of the list. Save it before you change anything. After that the node can point backwards, and the walk continues from the saved link.

## Questions that lead there

1. Show `question`. Which node must be first when the walk ends?
2. Show `flipped` and `to-flip`, step 1. What did the first node point at, and what does it point at now?
3. Step both to the second pass. Why did the rest of the list stay safe?
4. Step both to the end. Which node is `previous` now, and why is it the answer?
5. How many passes does the walk make, and how many links does each pass change?

## Traps

- **Returning the old head.** Ask: "Which node has no link after the flip?" Let them run `returned-head-trap`, and look at the flipped row at the end.
- **Losing the rest of the list.** Ask what happens to the next node if you point the current one backwards first. Let them run `two-nodes`, and show the flip picture on that case.
- **Forgetting the empty list.** Ask what the walk does before its first step. Let them run `empty`.

## Prerequisites

- A linked list is nodes that each hold a value and a link to the next node.
- Using variables that hold a node, and moving them along the list.
