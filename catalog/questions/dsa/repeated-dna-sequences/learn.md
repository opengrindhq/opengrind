## Pattern

Every fixed-length window of a string goes into a lookup table; a window seen before is a repeat.

## Key insight

A ten-letter piece has only four letters to choose from in each place, so it fits in twenty bits. Two pieces match when their numbers match. Sliding the window one letter costs one shift, one add and one mask. So every window can be checked in constant time, and the whole string takes one pass.

## Questions that lead there

1. How many ten-letter windows does a string have? How many pairs of them?
2. What does it mean for two windows to match? Could you check that without comparing ten letters?
3. Each letter is one of four. How many bits does one letter need?
4. When you slide the window one step, what changes in the number, and what has to be dropped?
5. When a window repeats, how many times should its piece be in the answer?
6. Can a repeat start only at a multiple of ten?

## Traps

- **Listing a repeat every time it shows up again.** Ask: "If a piece shows up four times, how many times should it be in the answer?" Let them run `many-repeats`.
- **Cutting the string into blocks of ten.** Ask: "Where does a window that starts at position 1 come from in your blocks?" Let them run `overlap-trap`.
- **Forgetting to drop the oldest letter.** Ask: "After twenty letters, what should the code still remember?" Let them run `many-repeats`.

## Prerequisites

- Substrings and sliding a fixed-size window over a string.
- Bit shifts and masks, and that a letter from four choices fits in two bits.
- A hash set or table for seen values.
