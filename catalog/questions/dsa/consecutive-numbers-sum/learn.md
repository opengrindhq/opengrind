## Pattern

Counting with number theory: match each thing you want to count with a divisor, then count the divisors from the prime factors.

## Key insight

A run and its upside-down copy make a shape of `length × (first + last)` squares, which is always `2n`. The gap between the two sides is always odd, so one side is odd and the other even. The odd side divides `n`, and each odd divisor of `n` gives exactly one run back. So the answer is the number of odd divisors of `n`.

## Questions that lead there

1. Show `question`. Can you find another way to reach 6?
2. How would you find every way with no shortcut? Show `trying-starts`, then step through it. Why can't it miss one?
3. How much work is that when `n` is a billion?
4. Show the first stage of `run-rows`. What shape do you get if you fit an upside-down copy against the run? How wide is each row?
5. How many squares does the shape hold? Can its two sides both be even? Step through the rest of `run-rows`.
6. Now go backwards. Show the first stage of `splits`. Which rows can't be a run, and why?
7. Take the row 3 and 12. Which run does it give? Step through the rest of `splits`.
8. What do the odd numbers in the surviving rows have in common?
9. How can you count those without listing them? Show `take-primes`, then step through it.
10. What if a prime is still left when the search stops? Show `choices`, then step through it.

## Traps

- **Counting every divisor of n.** Ask whether an even divisor can be the odd side of a split. Show the picture evens-too, then step through it. Let them run `billion`.
- **Trying lengths only up to the square root of n.** Ask how long a run can be before its sum passes n. Show the picture three-lengths, then step through it. Let them run `twenty-one`.
- **Forgetting the last prime.** Ask what is left of 21 when the search stops, and what that does to the count. Let them run `twenty-one`.
- **Trying every start.** It is right on small numbers, but too slow near a billion. Let them run `prime-near-limit`.

## Prerequisites

- Odd and even numbers, divisors, and the remainder operator.
- Splitting a number into primes by trying divisors up to its square root.
