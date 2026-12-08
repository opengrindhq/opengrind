## Pattern

A window that slides one step at a time, where the answer is the largest value in the window. Keep only the numbers that could still become the answer.

## Key insight

A later, larger number beats every earlier, smaller number for as long as they share the window. Those smaller numbers can be dropped for good. The numbers that remain form a list with decreasing values, so its front is always the answer.

## Questions that lead there

1. For a window of size one, what is the answer? For a window of the whole array?
2. When the window slides, what changes in the answer, and what does not?
3. If a small number comes before a large one, can the small one ever be the answer again?
4. What does the list of candidates look like, in order of value?
5. How do you know when the front has left the window?
6. How many times can each index enter and leave the list?

## Traps

- **Keeping a maximum that has left the window.** Ask: "The largest number has slid out of the window. Is it still inside it?" Let them run `fading-leader`.
- **Dropping the front one step late.** Ask: "With a window of one, how many numbers should the answer look at?" Let them run `unit-width`.

## Prerequisites

- Sliding windows over an array with two indices.
- Using a double-ended queue, adding and removing at both ends.
- Reasoning about which values can still matter.
