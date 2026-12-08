## Pattern

Bits across a range. Look at what the two ends have in common, and work out what the numbers in between must do.

## Key insight

Where the two ends first differ, some number in the range has that bit at 0 and another has it at 1. So that bit and every bit below it cancel out. Everything above it is the same at both ends, and it survives.

## Questions that lead there

1. Write 20 to 23 in binary. Which bits are the same in all three numbers?
2. Does a bit that changes inside the range survive the AND? Why not?
3. How can you tell from the two ends alone which bits are the same across the whole range?
4. If you remove the lowest bit from both ends, what happens to the bits you have left?
5. How many times must you remove a bit before the two ends agree?
6. Once they agree, what must you do to put the bits back in their real places?

## Traps

- **Only the ends.** Ask what happens to the numbers in the middle. Let them run `nine-to-fifteen`.
- **Forgetting the shift back.** Ask what the shared value means once the bits have been removed. Let them run `eight-to-thirteen`.
- **Scanning the range.** Ask how many numbers 0 to 2^31 - 1 holds. Let them run `whole-range`.

## Prerequisites

- Binary numbers and the bitwise AND.
- Shifting bits left and right, and what each shift does to a number.
