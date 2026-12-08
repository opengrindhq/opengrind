## Pattern

A single walk along a list, where one link moves past a block of nodes and the walk repeats.

## Key insight

Removing nodes from a linked list means moving one link past them. Keep a pointer on the last node you kept, and once you know how far to jump, set its link and carry on from where you land.

## Questions that lead there

1. Cross out the nodes that go in a short list. What pattern repeats?
2. After the first block is removed, what is the next thing to do?
3. Which node's link changes when you remove a block?
4. What should happen if the list ends in the middle of a keep or a skip?
5. Do you need to copy the values, or can you move links instead?
6. How many times does each node get visited?

## Traps

- **Stopping after one round.** Ask what happens to the nodes after the first removed block. Let them run `remove-once-only`.
- **Removing one node too few.** Ask how many nodes should disappear in each block. Let them run `skip-one-short`.

## Prerequisites

- Walking a linked list with a pointer and changing its links.
- Keeping a pointer on one node while another moves ahead.
