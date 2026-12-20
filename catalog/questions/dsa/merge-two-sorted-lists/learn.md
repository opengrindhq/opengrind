## Pattern

Two sorted lists combined by always taking the smaller front node, then attaching what is left of the other list in one link.

## Key insight

Each list is sorted, so every node behind a front is at least as big as that front. The smallest node not yet placed is always one of the two fronts. Once one list runs out, the rest of the other is already in order and no smaller than the last node placed.

## Questions that lead there

1. Show `question`. What is the simplest way to get one sorted list out of these nodes? What does it cost, and what does it ignore?
2. The lists are already sorted. Where is the smallest value that has not been placed yet?
3. Once you have taken one front, what is the new question? How is it like the old one?
4. How do you join a node onto the end of the result without walking it each time? What do you keep a pointer to?
5. What is awkward about the very first node? How does a spare node in front of the result help?
6. Show `splice`, then step through it. At each step, why is the node linked the smallest one left?
7. At the last step `list2` runs out. Why can the rest of `list1` go on in one link, without more comparing?
8. What does the function return: `dummy` or `dummy.next`? Why?
9. How many times is each node linked? What does that make the time, and the extra space?

## Traps

- **Losing the leftover.** Ask what happens to the nodes still in list2 when list1 runs out first. Let them run `second-longer`.
- **Hanging one whole list after the other.** Ask whether the list with the smaller head can simply go first. Let them run `crossing-pairs`.
- **An empty list.** Ask what the loop does when one list has no nodes, and what is returned. Let them run `first-empty`.
- **Returning the spare.** Ask what the first value of the answer is if the code returns dummy.

## Prerequisites

- Following links between nodes, and changing where a node points.
- Comparing two sorted sequences in one pass.
