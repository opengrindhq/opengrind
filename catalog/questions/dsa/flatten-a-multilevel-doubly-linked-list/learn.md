## Pattern

Depth-first traversal of a nested list: finish everything below a node before moving on along its level.

## Key insight

A child list is a list of the same kind, so the same walk can flatten it first. Then only the links at its two ends change, as long as the node that came next was saved.

## Questions that lead there

1. Show `question`. Which node comes right after 1 in the answer, and which comes right before 5?
2. If you point 1's next at its child straight away, how do you get to 5 afterwards? Show `lost-rest`, then step through it.
3. What if you change no links until you know the whole order? Show `collect`, then step through it. Why does the child go on the stack after the next node?
4. That keeps every node in a second list. Which nodes really get a different neighbour?
5. Look at the child list on its own. What kind of thing is it, and what can you already do with it?
6. Once a child list is flat, which two of its nodes do you need to link it into the gap?
7. So what should the function return? Show `splice`, then step through it. Ask which nodes turn orange, and why the others don't.
8. What changes when nothing comes after the node with the child?

## Traps

- **Losing the rest of the level.** Ask: "You just overwrote this next pointer. Who still knows the node it led to?" Let them run `trap-middle-child`.
- **Stale prev pointers.** Ask which node should point back at the end of the child list. Let them run `trap-prev-links`.
- **Assuming there is always a next node.** Let them run `child-at-end`.
- **Returning the wrong end.** Ask what the last node is when the last node of a list has a child of its own. Let them run `deep-two-levels`.

## Prerequisites

- Doubly linked lists, and what a prev pointer means.
- Recursion, and using the value a call returns.
