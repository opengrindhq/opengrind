## Pattern

Check each number in a range against a rule, and count the ones that pass.

## Key insight

Whether the digit sum is even depends on every digit, not on whether the number is even. The limit is small, so we can add up the digits of every number from 1 to `num`.

## Questions that lead there

1. Show `question`. Which of these numbers have an even digit sum? How did you decide for 10 and for 11?
2. Would it be enough to count the even numbers? Show `even-number`, then step through it. Why does it work up to 9, and what goes wrong at 10?
3. How can you get the last digit of a number? How do you take that digit off, and when do you stop?
4. How many numbers are there to check, and how many digits can each one have? Is that too much work?
5. Show `check-each`, then step through it. Why does 11 count when 10 does not?
6. When one number is finished, what has to start again at 0 for the next one, and what has to stay?

## Traps

- **Checking the number instead of its digit sum.** Ask: "Is 10 an even number? Is its digit sum even?" Let them run `parity-trap`.
- **Stopping one short of num.** All three examples still pass. Ask: "Is num itself in the range?" Let them run `upper-bound-trap`.
- **Not starting the digit sum again for each number.** Ask what the sum holds when the second number begins. Let them run `example-1`: it gives 6 instead of 5.

## Prerequisites

- A loop inside a loop.
- Integer division and remainders.
- Telling whether a number is even.
