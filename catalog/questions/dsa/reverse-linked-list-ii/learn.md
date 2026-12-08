## Pattern

Change a part of a list in place by moving its nodes one at a time, with a dummy node in front so the head can change too.

## Key insight

Reversing a range is the same as moving each node after the first one in front of the range. The first node of the range never moves: it ends up as the last node of the reversed range. A dummy node in front of the head makes the first position behave like every other one.

## Questions that lead there

1. Which nodes change, and which must keep their links? Where does the range start?
2. If you lifted one node and put it in front of the range, what would the range look like?
3. How many lifts reverse a range of three nodes? Of five? Count them.
4. What happens to the head when the range starts at position 1? Who points to the new first node?
5. Why is the node that starts the range the one that stays put?

## Traps

- **Stopping one node early.** Ask: "How many lifts does a range of three need?" Let them run `whole-list`.
- **Keeping the old head.** Ask: "If the range starts at position 1, is the first node still the same?" Let them run `head-moves`.
- **A range of one node.** When left equals right, nothing should change. Ask what the loop does then. Let them run `single-node`.

## Prerequisites

- Linked lists: following `next` links and changing them.
- Dummy nodes, and why they remove special cases at the head.
