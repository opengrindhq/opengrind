## Pattern

Two sorted sequences combined by always taking the smaller front item, then attaching what is left over.

## Key insight

Both lists are sorted, so the smallest value not yet placed is always at one of the two fronts. Once one list is used up, the rest of the other list is already in order and can be attached as it is.

## Questions that lead there

1. Both lists are sorted. Where is the smallest value that has not been placed yet?
2. After you pick one front node, what happens to the node you did not pick?
3. What do you have to do when one list runs out before the other?
4. How many times does each node get linked, and does the cost grow with the lists?
5. What should the function return if one of the lists is empty?

## Traps

- **Leftovers.** Ask what happens to the nodes still in list2 when list1 is used up. Let them run `second-longer`.
- **Whole lists.** Ask whether one list can simply be hung after the other. Let them run `crossing-pairs`.
- **Empty input.** Ask what the head is when a list has no nodes. Let them run `first-empty`.

## Prerequisites

- Following links between nodes, and changing where a node points.
- Comparing two sorted sequences in one pass.
