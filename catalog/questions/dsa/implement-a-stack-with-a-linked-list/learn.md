## Pattern

Keep a collection that is changed and read at one end only.

## Key insight

A stack reads and changes its top value. A linked list can change its first node in one step, so if the top is the first node, every operation is quick.

## Questions that lead there

1. Which value does a stack give back first? Which end of a list holds that value?
2. What does it cost to add a value at the far end of a list you only have a pointer to the front of?
3. If you add and remove at the front, what does the list look like after each call?
4. What happens to the count when pop is called on an empty stack?
5. Does top need to look at more than one node?
6. Which operations need a count, and which can read the list directly?

## Traps

- **Giving back the oldest value.** Ask: "Which value does a queue give back first, and which should a stack give back?" Let them run `trap-fifo`.
- **Keeping an old top.** Ask: "After a pop, what should top give back?" Let them run `trap-stale-top`.
- **Popping an empty stack.** Ask: "What should pop do when there is nothing to remove?" Let them run `pop-an-empty-stack` and then `drain-past-empty`.

## Prerequisites

- Changing the first node of a linked list.
- Keeping a count alongside a structure.
