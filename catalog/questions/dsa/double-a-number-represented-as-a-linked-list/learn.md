## Pattern

Arithmetic on a number stored digit by digit, where the carry travels the opposite way to the list.

## Key insight

A carry moves toward the most significant digit, but the list starts at that digit. So the work has to begin at the last node. Reversing the list, doing the arithmetic, and reversing back gets that order without extra memory.

## Questions that lead there

1. If you double 6 on its own, what part of the answer is final?
2. Where does the tens part of that double go?
3. Which digit has to be finished first?
4. Can you walk the list from the front and still know the carry?
5. What is left over after the first digit, and where should it go?
6. Does the number ever grow by one digit? How would you notice?

## Traps

- **Dropping the carry.** Ask: "Is anything left over after the first digit?" Let them run `single-five`.
- **Doubling each digit alone.** Ask: "What does the tens part of a double become?" Let them run `four-six`.

## Prerequisites

- Linked list traversal and pointer changes.
- Carrying a remainder in addition or doubling.
- Why reversing a list is a pass that changes only pointers.
