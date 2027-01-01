## Pattern

Count one place at a time. Ask how many numbers have the digit in that place, not how many such digits each number has.

## Key insight

A 0 in a place is written only when something stands above it. So the part of `n` above the place gives the number of whole blocks, and the part below says how much of the last block fits.

## Questions that lead there

1. Show `question`. How many zeros do you write, and which numbers hold them?
2. How would you count with no cleverness at all? Show `read-all`, then step through it. What are all the grey numbers?
3. How many numbers would that read for `n = 10^9`?
4. How often does the last digit come round to 0? Could you count those numbers without reading them?
5. Take only the tens place of 205. Show `blocks` with just its rows. What can the hundreds digit be when the tens digit is 0?
6. Is there a tens digit in 7? Show the row with nothing above crossed out.
7. Which of the other rows fit completely, and how many numbers does each hold? Show the whole block.
8. How many numbers of the last row fit under 205? Why one more than 5? Show the cut block.
9. What if `n` were 215? Would the last row still be cut short?
10. Show `by-place`, then step through it. At each step, ask for the count before the sentence gives it.
11. Why is there nothing to add at the highest place?

## Traps

- **Adding one per number instead of one per zero.** Ask how much 100 adds. Let them run `trap-two-hundred`.
- **Counting the row with nothing above.** Taking the whole part above, without subtracting one, counts zeros nobody writes. Let them run `example-1`: the total comes out as 13, not 2.
- **Treating the last block as whole.** When the digit of n is 0, the part below it cuts the block. Let them run `example-3`: the total comes out as 20, not 12.
- **Forgetting the plus one in the last block.** The lower part can be all zeros, and that counts. Let them run `ten`: the total comes out as 0, not 1.

## Prerequisites

- Reading a digit of a number with division and remainder.
- Place value: units, tens, hundreds.
