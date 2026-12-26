## Pattern

A sum over the numbers that at least one of a few divisors divides. Add one sum for each divisor, then correct for the numbers they share. This is called inclusion-exclusion.

## Key insight

The multiples of one divisor have a sum you can write down without a loop. Adding the sums for 3, 5 and 7 adds a shared number more than once. Take away the sums for 15, 21 and 35, then add back the sum for 105, and every number is counted exactly once.

## Questions that lead there

1. Show `question`. Which numbers count, and which one do two divisors share?
2. How would you get the total with a loop? Show `scan`, then step through it. Before 10, ask what happens to the total.
3. How many passes does the loop take when `n` is a billion?
4. Show `one-divisor`, one part at a time. How many boxes does each row have once the copy is in?
5. What is the sum of the multiples of 3 up to 30, by the same formula?
6. Show `seven-sums`, then step through it. After the row of 7 turns blue, ask which numbers have been added twice.
7. Which numbers do 3 and 5 share? Why is that the multiples of 15?
8. Show `every-kind`, one row at a time. Before the second row of counts, ask what happens to 105.
9. How does the last row show that the answer is right for any `n`?

## Traps

- **Adding shared numbers twice.** Ask: "Which numbers did you add more than once?" Let them run `thirty`, where it gives 340, not 274.
- **Forgetting to add 105 back.** Ask how often 105 is counted after the take-aways. Let them run `two-hundred-ten`, where it gives 11760, not 12075. Every test with n below 105 still passes.
- **Leaving out 7.** Ask: "Does 49 count, and which divisor says so?" Let them run `forty-nine`.
- **Stopping before n.** Ask: "Is n itself in the range?" Let them run `twelve`, where it gives 40, not 52.

## Prerequisites

- Loops and the remainder operator.
- Division that rounds down.
