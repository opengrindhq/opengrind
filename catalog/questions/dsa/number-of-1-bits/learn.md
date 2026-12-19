## Pattern

Bit manipulation: work on the bits of an integer directly, and let one arithmetic step do the work of a loop over bit positions.

## Key insight

Taking one away from `n` turns its lowest 1 into 0 and every 0 under it into 1, and leaves the bits above alone. So `n & (n - 1)` is `n` with exactly its lowest 1 cleared. Each pass removes one 1, so the loop runs once per 1 bit, not once per position.

## Questions that lead there

1. Show `question`. How would you count the ones of 21 by hand?
2. How can code read the bit at one position without turning `n` into text?
3. How many positions does a number up to `2^31 - 1` have? How many of those passes find a 0 for 21?
4. Write 20 and 19 in binary, one above the other. What did taking one away change, and what did it leave alone?
5. If you AND those two rows, which bits survive? What is gone?
6. Show `clear-lowest`, then step through it. What does each step remove, and what becomes of the bottom row?
7. When does the loop stop, and why is `count` then the answer?

## Traps

- **Stopping the loop one step early.** Ask: "What does a loop that runs while `n > 1` do on 1?" Let them run `one`.
- **Checking too few positions.** Ask: "What is the highest bit position a number up to `2^31 - 1` can have?" Let them run `top-bit-thirty`.
- **OR or XOR in place of AND.** Ask what `20 | 19` and `20 ^ 19` give in binary. Neither is 20 with one bit gone.
- **The widest input.** Ask how many passes each approach makes when every bit is 1. Let them run `max-value`.

## Prerequisites

- Binary notation and place values.
- Bitwise AND, OR and XOR, and right shifts.
- Subtraction with a borrow, in binary.
