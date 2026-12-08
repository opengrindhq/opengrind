## Pattern

Walk a sorted list once, and cut out whole stretches of equal values at a time.

## Key insight

In a sorted list, equal values sit next to each other. So every value is either a single node, or a run that must go in full. A pointer that stays on the last kept node can jump past a whole run without ever looking back.

## Questions that lead there

1. Write the counting version out loud. How many times does it scan the list?
2. In a sorted list, where can copies of the same value be?
3. If a value repeats, do any of its copies stay?
4. When you find a repeated value, how far should you move before you decide what to do next?
5. Which node do you need to keep a hold of, so the list stays joined after a cut?
6. What goes wrong if the first node of the list is part of a run?

## Traps

- **Keeping one copy.** A repeated value has to vanish completely. Let them run `trap-inner-pair`.
- **Forgetting the head.** A run at the start of the list has to go too. Let them run `trap-head-run`.
- **Removing only a pair.** A run of three or more keeps a copy if you step past only two nodes. Let them run `all-equal-run`.

## Prerequisites

- Linked lists: changing a `next` pointer to cut a node out.
- Why a placeholder node in front of the head makes the first node no different from the rest.
- Two pointers that move through the list at different times.
