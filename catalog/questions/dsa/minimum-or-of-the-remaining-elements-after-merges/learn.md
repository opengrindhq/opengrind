## Pattern

Build the smallest answer one bit at a time, from the top, with a quick scan that says whether each bit can go.

## Key insight

One scan finds the fewest merges that leave only a target's bits. A high bit is worth more than all the bits below it, so testing the bits from the top settles each one for good.

## Questions that lead there

1. Show `question`. When two neighbours merge, which bits can the new value have?
2. After some merges, each value left came from a run of neighbours. How many merges does a run of three values cost?
3. How many ways are there to cut 100,000 values into runs? What would be easier to check than the best cut?
4. Suppose the values left may use only the bits of 0. How would you reach that with few merges? Show `one-target`, then step through it to the end of target 0.
5. A piece has just lost its last red bit. Why close it now, and not take one more value?
6. The rows ran out and the last piece is still open. What happens to its values?
7. How does one scan per target give the answer? Show `every-target`, then step through it.
8. How many scans could that take when values go up to 2^30?
9. Which is worth more: the 8, or the 4, the 2 and the 1 together? So which bit should we settle first?
10. To test life without the 8, which target gives us the best chance? Show `one-test-per-bit`, then step through it.
11. Target 3 failed. Why don't we have to test 0, 1 and 2?

## Traps

- **Counting the piece left open at the end.** It still has a bit the target lacks, so it must join the piece before it. Let them run `two-no-merges`: the code returns 2, not 3.
- **Comparing sizes, not bits.** Checking that the AND is at most the target lets 3 pass for target 6, though 3 has the 1 and 6 does not. Let them run `example-1`: the code returns 6, not 7.
- **Starting the AND at 0.** Every value then fits every target at no cost. Let them run `single-value`: the code returns 0, not 13.
- **Settling the low bits first.** The merges get spent on small savings. Let them run `wide-gaps`: the code returns 16, not 1.
- **Starting one bit too low.** Values go up to 2^30 - 1, so bit 29 can be needed. Let them start with only 29 bits allowed and run `top-bit-pair`: the code returns 536870911, not 1073741823.

## Prerequisites

- Bitwise AND, OR and NOT, and reading a number in binary.
- One pass over an array with a running value.
- Saying why a choice made early never has to be undone.
