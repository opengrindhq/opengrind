## Pattern

Bit manipulation on a fixed width: read the bits of a 32-bit number one at a time, or move them in blocks with masks and shifts.

## Key insight

The width is always 32, leading zeros included, so bit p has one mirror place: 31 - p. Reading `n` from its lowest bit, and pushing each bit in at the end of `result`, takes every bit there after exactly 32 passes. Swapping also works: two neighbouring blocks that are each backwards inside, once swapped, make a double block that is backwards.

## Questions that lead there

1. Show `question`. The answer reads these 32 digits backwards. Which row holds its first digits, and why do the zeros matter?
2. How would you do it with text? What goes wrong for 13 if you forget the padding?
3. How can code read the lowest bit of `n`, then the next, without turning `n` into text?
4. If each bit goes in at the end of `result`, what happens to the bits already there?
5. When can the loop stop? Show `stops-early`, then step through it. At the last step, ask: `n` is 0, so is `result` the answer?
6. How many more passes do the four bits need? So how many does the loop make in all?
7. Take bit p. Which pass reads it, and how many passes push it up after that? Where does it end?
8. Now move many bits at once. Show `swap-groups` up to the first swap. Which bits moved left, and how far?
9. Each pair is backwards now. What single swap makes every four bits backwards? Step on to the end.
10. How would a mask pick out every other bit, so that one line of code swaps all the neighbours?

## Traps

- **Stopping when n reaches 0.** Ask how many digits the answer has when the input is 1, and where its one 1 must go. Let them run `one-bit`.
- **Dropping the top bit.** Ask what becomes of bit 31 when the code treats n as signed. Let them run `top-bit-only`.
- **Shifting the wrong way.** Ask where the lowest bit of 5 must end up. Check it with `low-odd`.
- **A missing swap.** Ask what 13 gives when the halves are never swapped. Each swap must run once. Check it with `example-1`.

## Prerequisites

- Binary digits and place values, with leading zeros.
- Shifts, and bitwise AND and OR.
- Masks that pick out every other bit, pair or block.
