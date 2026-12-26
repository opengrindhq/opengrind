## Pattern

Split a linked list into two chains in one walk, adding each node at a tail, then join the chains.

## Key insight

A node's group depends only on its own value, so each node can be placed for good the moment it is met. Adding at the tail keeps the original order. Two links at the end finish the list: one ends the even chain, one joins the chains.

## Questions that lead there

1. Show `question`. What decides whether a node goes in front? Do you need to see any other node to know?
2. With all the extra memory you like, how would you do it? Show `relink`, then step through it. What do the arrays cost?
3. The nodes already have links. What could you change during the walk, so no array is needed?
4. Show `split` at its start. Where should the first node go? And the next one?
5. A chain already has nodes. Where must a new one go, so the old order is kept? What do you remember to get there in one step?
6. Step through `split`. The walk is over. Which links are still missing or wrong?
7. Show `links`, then step to the end of the walk. Where does the last even node point? What happens if you join the chains now?
8. What if every value is even? What if every value is odd?

## Traps

- **Splitting by place.** Ask whether a node's place in the list decides its group. Let them run `two-nodes-even-first`.
- **Adding each node at the front of its chain.** Ask what order the odd nodes come out in. Let them run `odd-order-trap`, then show the picture that adds at the front.
- **Not ending the even chain.** Ask where the last even node points after the walk. Let them run `typical-mixed`, then show the picture of the links, at the step that removes the last grey arrow.
- **Joining from an empty odd chain.** Ask what the odd tail is when no value is odd. Let them run `all-even`.
- **Testing for a remainder of 1 in C++, Java or JavaScript.** Ask what -5 % 2 gives there. Let them run `negative-values`.

## Prerequisites

- Walking a singly linked list and changing its next pointers.
- Keeping a tail, so a node can be added at the end without a walk.
