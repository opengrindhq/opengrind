## Pattern

Walking a linked list in rounds, and removing a whole block of nodes by changing one link.

## Key insight

The kept nodes are already in the right order, so nothing has to be copied. Stop on the last node to keep, find the first node after the ones to remove, and link the two. The next round starts there.

## Questions that lead there

1. Show `question`. Here m is 1 and n is 2. Which nodes stay, and what repeats along the list?
2. How would you do it without changing any link? Show `copy-kept`, then step through it. What does that way cost?
3. The kept nodes are already in the list. Which links between them are wrong?
4. To take a block of nodes out, how many links have to change, and which node holds that link?
5. Why must one marker wait on the last kept node while another goes ahead? Show `walk`, then step through it.
6. In the lower row, when do the crossed nodes leave? Why both at once?
7. Where does the next round start?
8. What if m is 2, and the list ends in the middle of a round? Show `keep-two`, then step through it.
9. What if we pass one node too few? Show `one-short`, then step through it. Why is every later round wrong too?
10. How many times is each link followed, and what do we have to remember?

## Traps

- **Stopping after one round.** Ask what happens to the nodes after the first removed block. Let them run `remove-once-only`.
- **Removing one node too few.** Ask how many nodes should go in each round, and where the next round starts. Let them run `skip-one-short`.
- **Running past the end while keeping.** Ask what happens when the list has fewer than m nodes. Let them run `m-larger-than-list`.
- **Running past the end while removing.** Ask what happens when fewer than n nodes are left. Let them run `m-equals-length`, where none are.

## Prerequisites

- Walking a linked list, and changing a link to take a node out.
- Keeping a marker on one node while another moves ahead.
