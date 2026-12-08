## Pattern

Parity bookkeeping: track one bit of the running total, and count how many earlier totals had each bit.

## Key insight

A run's total is odd exactly when the running totals at its two ends differ in parity. So you never need the sums themselves, only how many earlier running totals were odd and how many were even.

## Questions that lead there

1. How many runs does a list of 100,000 numbers have? Can each one be added up in time?
2. What does adding an even number do to whether a total is odd? What does adding an odd number do?
3. If you know the running total at two positions, how do you get the total of the run between them?
4. When is that difference odd?
5. So what do you need to remember about the running totals you have already passed?

## Traps

- **Forgetting the empty total.** Ask: "Which running total does a run that starts at the first number begin from?" Let them run `starts-odd`.
- **Judging a run by its last number.** Ask: "Does an earlier number change the total of a run?" Let them run `even-tail`.
- **Counting only single numbers.** Ask: "Do runs of two or more numbers count?" Let them run `repeated-odd`.

## Prerequisites

- Running totals and prefix sums.
- Reducing a large count modulo a prime.
