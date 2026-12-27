## Pattern

Walk a linked list one group at a time, and reverse some of the groups in place.

## Key insight

The size of a group says how many nodes it has room for. The count says how many it holds, and only the count decides. Count first, then turn an even group with `new_head` starting on the node after it, and link the node before the group to its new first node.

## Questions that lead there

1. Show `question`. How big is each group, and which ones come back reversed?
2. If the values were in an array, how would you do it? What would that cost?
3. In the list itself, how do you find out how many nodes a group holds?
4. Show `groups`, then step to the third group. What decides whether a group is reversed?
5. The next group has room for four nodes, but two are left. What should happen to them? Step on and see.
6. The first group has no node before it. What does the placeholder save you from?
7. Now turn one group. Its first node will end up last. Which node must it link to?
8. So where should `new_head` start? Show `links`, then step through the first even group.
9. When 2 is turned, 3 drops out of the lower row. What keeps it from being lost?
10. Both nodes are turned. Which link is still wrong?
11. Where does `prev` go after a reversed group, and where after one left alone?
12. What if we reverse only full groups? Show `full-only`, then step through it.
13. How many times is each node visited, and what do we have to remember?

## Traps

- **Leaving a short last group alone.** Ask what the rule says about two nodes at the end. Let them run `partial-even-tail`.
- **Testing the size, not the count.** A last group with room for four may hold three. Let them run `odd-short-tail`.
- **Starting new_head on nothing.** The turned group then ends the list, and the rest is lost. Let them run `example-1`.
- **Moving prev to the old last node after a reversal.** That node is now first in its group, so the next group starts too early. Let them run `example-1`.
- **Not linking the node before the group.** It still links to the old first node, so the rest of the group is lost. Let them run `three-nodes`.

## Prerequisites

- Following and changing `next` links in a singly linked list.
- Reversing a whole linked list in place.
