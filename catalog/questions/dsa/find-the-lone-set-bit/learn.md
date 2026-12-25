## Pattern

Bit manipulation: one subtraction and one AND tell whether a number has a single set bit.

## Key insight

Subtracting 1 turns the lowest set bit into 0 and the zeros after it into ones, and leaves the bits to its left alone. So `n AND (n - 1)` is `n` without its lowest set bit. For `n` above zero, it is 0 only when that was the only set bit. Then the length of `n` in binary, its bit length, is the position.

## Questions that lead there

1. Show `question`. Where do we start counting positions, and which position is the set bit in?
2. How would you do it by looking at every bit? What do you have to remember on the way?
3. You have found the lowest set bit. What else must be true before you can return its position?
4. Show `lone` and take the first step. What did subtracting 1 change in 32, and why did it stop there?
5. Take the second step. Which bits are 1 in both rows, and what does a result of 0 tell you?
6. Show `second-bit`, then step through it. Why did the subtraction never reach the blue bit?
7. Go back to the last step of `lone`. Why is the bit length of `n` also the position?
8. What does the test say for zero? Show `zero-slips`, then step through it.
9. What if we just stopped at the lowest set bit? Show `stops-early`, then step through it.

## Traps

- **Treating zero as a number with one set bit.** Ask how many set bits zero has, then what the test says. Let them run `zero-input`.
- **Counting positions from 0.** Ask which position the statement gives the bit on the far right. Let them run `bit-two`.
- **Stopping at the lowest set bit.** Ask what could be to its left. Let them run `low-set-high-set`.

## Prerequisites

- Binary numbers, and what a set bit is.
- Bitwise AND, and shifting right.
- Subtraction with a borrow, in binary.
