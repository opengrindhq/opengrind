## Pattern

Split a linked list into two chains in one pass, adding each node at a tail, then join the chains.

## Key insight

A node's group depends only on its own value, so each node can be placed for good the moment it is met. Adding at the tail keeps the original order. Two links at the end finish the list: one ends the large chain, one joins the chains.

## Questions that lead there

1. Show `question`. What decides whether a node goes in front? Do you need to see any other node to know?
2. With all the extra memory you like, how would you do it? What would you store?
3. The nodes already exist. What could you change instead of copying them?
4. Show `split` at its start. Where should the first node go? And the next one?
5. A chain already has nodes. Where must a new one go, so the old order is kept? What do you remember to get there in one step?
6. Step through `split`. What happens to the 6, when `x` is 6?
7. The walk is over. Which links are still missing or wrong?
8. Show `links`, then step to the end of the walk. Where does the last large node point? What happens if you join the chains now?
9. What if every node belongs in the same chain?

## Traps

- **Treating a value equal to x as small.** Ask which group a value of exactly x belongs to. Let them run `equal-to-x-trap`.
- **Adding each node at the front of its group.** Ask what happens to the nodes already there. Let them run `order-trap`.
- **Not ending the large chain.** Ask where the last large node points after the walk. Let them run `two-nodes-swap`, then show the picture of the links, at the step that removes the last grey arrow.
- **Joining from an empty small chain.** Ask what the small tail is when no value is below x. Let them run `all-equal`.

## Prerequisites

- Walking a singly linked list and changing its next pointers.
- Keeping a tail pointer, so a node can be added at the end without a walk.
