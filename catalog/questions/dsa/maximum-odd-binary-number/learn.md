## Pattern

Fix the one bit that the rule forces, then place the rest greedily, the most valuable places first.

## Key insight

A binary number is odd only when its last bit is 1, so one 1 is pinned to the end. Every place further left is worth more, so the other 1s go to the front and the 0s fill the middle. Only the number of 1s and 0s matters.

## Questions that lead there

1. Show `question`. When you change the order of the bits, what stays the same?
2. How could you find the answer with no cleverness at all? Show `step-down`, then step through it.
3. How many odd numbers might that try for 100 bits?
4. Show `moves` at its first stage. What is each place worth? Which one can make the number odd?
5. So where must one of the 1s go? Show the next stage.
6. Take one of the other 1s. What happens to the number if it moves left, into a place that holds a 0? Step through the last two stages.
7. When can no move add anything more? What does the string look like then?
8. Did it matter where the bits started? What is the least you need to know about the string?
9. Show `claim`, then step through it. Which place does each 1 claim, and what do the 0s get?
10. What happens when the string has a single 1?

## Traps

- **Leaving the other bits in their old order.** Ask: "Is there a 1 that could still move left?" Let them run `trap-keep-order`.
- **Putting every 1 at the front.** Ask: "What is the last bit of your result?" Let them run `trap-sorted-desc`.

## Prerequisites

- Reading a binary number: each place is worth twice the place to its right.
- Building a string by repeating a character.
