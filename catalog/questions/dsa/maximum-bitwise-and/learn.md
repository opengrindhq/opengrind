## Pattern

Build the largest answer one bit at a time, from the top. Test each bit by counting the numbers that can still give it.

## Key insight

A bit is worth more than all the bits below it, so if two numbers can share it, the answer has it. Every number without it is then out, and lower bits are judged only on the numbers still in.

## Questions that lead there

1. Show `question`. When does the AND of some numbers have a one in a place?
2. You may choose three numbers, or more. Can a third number ever make an AND larger?
3. How would you find the best pair with no cleverness at all? Show `every-pair`, then step through it.
4. The largest number is 13. Why is it not in the best pair?
5. How many pairs do 1,000 numbers make? And 100,000?
6. Which is worth more: the 8, or the 4, the 2 and the 1 together?
7. Three numbers have the 8. Can the best AND do without it?
8. So which number can never be chosen now? Show `top-down` up to the eight.
9. Two numbers have the 4. Why does the answer still not get it? Show the next stage.
10. Step through the rest of `top-down`. Which pair is left, and what does it give?
11. How can one test on a number tell you that it is still in and also has the new bit?

## Traps

- **Judging each bit on the whole list.** The bits kept may never meet in two numbers. Let them run `example-4`: the code returns 15, not 10.
- **Letting one number keep a bit.** At least two must be chosen. Let them run `pair-with-zero`: the code returns 8, not 0.
- **Using the largest number in every pair.** Let them run `tempting-top-value`: the code returns 8, not 9.
- **Starting from the low bits.** A small bit throws out the numbers that hold a big one. Let them run `example-4`: the code returns 3, not 10.
- **Testing for any shared bit.** A number must have every bit of the candidate, not one of them. Let them run `example-2`: the code returns 15, not 8.
- **Testing for an equal number.** A number with extra bits still counts. Let them run `example-1`: the code returns 0, not 6.
- **Starting one bit too low.** Values go up to 10^9, so bit 29 is needed. Let them start at bit 28 and run `value-limit-pair`: the code returns 463129088, not 1000000000.

## Prerequisites

- Bitwise AND and OR, and reading a number in binary.
- Setting one bit of a number with a shift.
- Loops over a list, one inside another.
