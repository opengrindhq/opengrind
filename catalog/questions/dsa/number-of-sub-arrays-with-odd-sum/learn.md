## Pattern

A running total from the front of the list, kept only as odd or even, and a count of how many earlier totals were of each kind.

## Key insight

A run's total is the running total at its end minus the running total just before it. That is odd exactly when one of the two is odd and the other even. So the odd runs that end here are counted by one question: how many earlier totals were of the other kind?

## Questions that lead there

1. Show `question`. Can you find a run of two numbers whose total is odd?
2. How would you count them all with no cleverness? Show `every-run`, then step through it.
3. Which additions did that repeat? Show `one-more-number`, then step through it.
4. How many runs does a list of 100,000 numbers have? Is one addition for each fast enough?
5. Look at the top row of that grid: 2, 3, 7, 10. How do you get the total of the run 4, 3 from it?
6. When is one number minus another odd? Try odd and even in each place.
7. So what do you need to remember about the totals you have already passed?
8. The total just turned odd. How many odd runs end here? Show `opposite-parity`, then step through it.
9. Why does the even counter start at one? Show `no-empty-total`, then step through it.

## Traps

- **Forgetting the empty total.** Ask: "What is the total before the first number, and is it odd or even?" Let them run `starts-odd`.
- **Judging a run by its last number.** Ask: "Does an earlier number change the total of a run?" Let them run `even-tail`.
- **Counting only single numbers.** Ask: "Do runs of two or more numbers count?" Let them run `repeated-odd`.
- **Leaving the count unreduced.** Ask: "About how many odd runs do 100,000 ones have?" Let them run `big-all-ones`.

## Prerequisites

- Arrays and a single pass over them.
- Odd and even numbers, and what adding or subtracting them gives.
- The remainder after dividing by a large number.
