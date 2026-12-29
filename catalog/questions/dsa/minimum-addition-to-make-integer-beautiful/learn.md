## Pattern

Greedy, one digit place at a time: round `n` up to a multiple of 1, 10, 100 and so on, and take the first result that fits.

## Key insight

Only a carry makes the digit sum smaller. Every number jumped over on the way to the next round number has a digit sum at least as big as the one just rejected.

## Questions that lead there

1. Show `question`. How do you tell whether a number is beautiful?
2. How would you find the smallest `x` with no cleverness at all?
3. Show `climb`, then step through it. What happens to the digit sum on most steps? Why?
4. When does the sum finally fall? What happened to the digits?
5. How long would counting up take if the answer were 76 billion?
6. So which numbers after 288 are worth checking? Show `jumps` at the start and let them point at the low columns.
7. Step to 290. Why was it safe to jump over 289?
8. Step to 300. Compare each skipped number with 290, place by place. Can any of them have a smaller sum?
9. What does rounding do when the number already ends in enough zeros?
10. Why does this always stop?

## Traps

- **Always adding something.** Moving to the next multiple even when the number is one already gives 3 instead of 0. Let them run `already-beautiful`.
- **Adding up the digits of x.** It is n plus x that must be beautiful. Zero has digit sum 0, so this version answers 0 at once. Let them run `example-1`.
- **Stopping at the first digit.** The rounding may have to carry past the front of the number. Ask what 4000 sums to, then let them run `carry-chain`.
- **Keeping the power of ten in 32 bits.** Ask how large n can be, then let them run `wide-answer` in C++ or Java.

## Prerequisites

- Adding up the digits of a number.
- Rounding up to a multiple with integer division.
- Saying why a greedy step is safe, at least informally.
