## Pattern

Bit manipulation: look at a number in binary, where a subtraction and two ANDs can replace a loop.

## Key insight

Multiplying by 4 moves every binary digit two places left. So a power of four has a single 1, and its position, counted from 0 on the right, is even. The other powers of two have their single 1 at an odd position. Two checks settle it: is there only one 1, and is its position even?

## Questions that lead there

1. Show `question`. How do you get from one power of four to the next?
2. If 64 is a power of four, what does that say about 16? And if 8 isn't one, can 32 be?
3. How could you turn that into a loop, and when must it stop? Show `quarter-to-one`, then step through it.
4. What is left at the end for 32? Show `quarter-stuck`, then step through it.
5. What would that loop do with zero?
6. Write 1, 4, 16 and 64 in binary. How far does the 1 move each time? Show `in-binary`.
7. Take its second step. Where is the 1 in 2, 8 and 32?
8. How can you check that a number has only one 1? Show `even-one` and step to the row called shared. What did taking one away change?
9. How can one AND tell you whether that 1 is at an even position? Take the last step.
10. Show `odd-one`. Which of the two checks does 32 fail?
11. Is the position check enough on its own? Show `second-one`, then step through it.

## Traps

- **Accepting every power of two.** Ask: "Is every power of two also a power of four?" Let them run `two-itself`.
- **Checking only that 4 divides it.** Ask whether 12 is a power of four. Let them run `twelve`.
- **Checking only the even positions.** Ask where the two 1s of 12 are. Let them run `twelve`.
- **Forgetting zero in the loop.** Ask: "What is a quarter of zero, and does 4 divide it?" Let them run `zero-input`.
- **Stopping a list of powers too soon.** Ask for the largest power of four the input can be. Let them run `top-power`.

## Prerequisites

- Binary notation and positions.
- Bitwise AND, and subtraction with a borrow in binary.
- Simple loops over integers.
