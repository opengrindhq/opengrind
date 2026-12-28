## Pattern

Two pointers at opposite ends of a list that rises and then falls. Each step writes the smaller end value, so the answer fills from smallest to largest.

## Key insight

The values climb to one peak and then fall, so the smallest is always the head or the tail. Take it away, and what is left still has one peak.

## Questions that lead there

1. Show `question`. What is special about the order of the values, compared with any list?
2. If you ignored that, how would you get the answer, and what would it cost?
3. Which parts of the list are already in order? In which direction do you have to read each one?
4. Is it enough to write one side after the other? Show `joined-sides`, then step through it.
5. Which value should have come second, and where was it waiting?
6. So where can the smallest value of the whole list be? Show `lowest-at-an-end`, one stage at a time.
7. After you take that value away, what shape do the others have?
8. What does that let you do, again and again? Show `smaller-end`, then step through it.
9. What if the two ends are equal? How many nodes should move?
10. Which node is written last, and where are `left` and `right` then?

## Traps

- **Writing the falling side after the rising side.** Ask which value should follow 1 when the tail holds 2. Let them run `concatenate-trap`.
- **Stopping when the two ends meet.** Ask which node has not been written yet. Let them run `single`.
- **Moving both ends when they are equal.** Ask how many values that step wrote. Let them run `zero-peak`.
- **Filling the answer from the back with the larger end.** Ask where the largest value sits in this list. Let them run `mid-peak`.

## Prerequisites

- Doubly linked lists: each node knows the next node and the previous one.
- Reading a list by index.
