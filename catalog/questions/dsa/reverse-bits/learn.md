## Pattern

Bit manipulation on a fixed width: read the bits of a 32-bit number, or move them in groups with masks and shifts, so that each one lands in its mirror place.

## Key insight

The width is fixed at 32, leading zeros included, so bit p always has one mirror place: 31 - p. Reading `n` from its lowest bit while building the answer from its lowest bit up puts every bit there, as long as the loop runs all 32 times. And 31 - p is p with all five bits of its place number flipped, so five swaps of ever bigger groups do the same in a fixed five steps.

## Questions that lead there

1. Show `question`. The answer reads these 32 digits backwards. Which row holds its first digits, and why do the zeros matter?
2. Where does bit 0 of `n` go in the answer? And bit 31?
3. How can code read the lowest bit of `n`, then the next, without turning `n` into text?
4. If each bit read is added at the bottom of `result`, how many times is it shifted up after that? Where does it end?
5. For 13, `n` is 0 after four passes. Should the loop stop there? What would 1 give if it did?
6. Write the place numbers 0 to 31 in binary. What does 31 - p do to the five bits of p?
7. Which mask and shift swap every bit with its neighbour? What swaps pairs, then nibbles, bytes and halves?

## Traps

- **Stopping when n reaches 0.** Ask how many digits the answer has when the input is 1, and where its one 1 must go. Let them run `one-bit`.
- **Dropping the top bit.** Ask what becomes of bit 31 when the code treats n as signed. Let them run `top-bit-only`.
- **Shifting the wrong way.** Ask where the lowest bit of 5 must end up. Check it with `low-odd`.
- **A missing stage.** Ask what 13 gives when the halves are never swapped. Each stage must run once.

## Prerequisites

- Binary digits and place values, with leading zeros.
- Shifts, and bitwise AND and OR.
- Masks that pick out every other bit, pair or group.
