## Pattern

Two pointers on one list: measure it first, then use the measurement to change its links once.

## Key insight

Shifting by the length of the list changes nothing, so only the shift modulo the length matters. Joining the last node to the head makes a ring, and then one cut gives the new list.

## Questions that lead there

1. What does one shift do to the list?
2. After how many shifts does the list look the same again?
3. Once you know the length, which node is the new last node?
4. How can you link the list so that the cut is a single change of pointers?

## Traps

- **Shifting one node at a time for a huge k.** Ask: "How many times would the loop run for two billion?" Let them run `max-nodes-huge-shift`.
- **Forgetting a shift of zero.** Ask what the cut does when no nodes move. Let them run `whole-laps-trap`.
- **Reducing the shift only once.** Ask what happens when the shift is more than twice the length. Let them run `big-shift-trap`.

## Prerequisites

- Walking a linked list and reading the next node.
- Setting and clearing links by hand.
