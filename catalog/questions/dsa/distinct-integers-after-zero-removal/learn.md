## Pattern

Digit DP: count the numbers up to a limit one place at a time, a whole block at once.

## Key insight

Deleting a zero makes a number smaller, and a number with no zero is its own result. So the answer is how many numbers up to `n` have no zero digit.

## Questions that lead there

1. Show `question`. What does 10 become, and what does 102 become? Can two numbers give the same result?
2. How would you find the answer with no cleverness? Show `every-number`, then step through it. What is different about 10?
3. Could you do that with `n` at a million billion?
4. Show `survivors` up to every number. Which ones change when their zeros go? Now show the numbers with a zero. Can what is left ever be bigger than `n`?
5. So which numbers are the results? Now show the numbers with no zero.
6. How many numbers with no zero have one digit? How many have two?
7. `n` is 35. Show `blocks` up to its start. Which numbers are below 35 whatever their second digit is? Step through it.
8. Every digit of 35 matched. Which number is left, and does it count?
9. What if `n` is 305? Can a number with no zero start like 30? Show `stop`, then step through it.
10. At each place, which digits settle a number, and which one leaves it undecided?

## Traps

- **Going on past a zero in n.** No number with no zero can match `n` there, so nothing after it counts. Let them run `three-oh-five`.
- **Forgetting n itself.** When `n` has no zero, it is a result too. Let them run `nine`.
- **Giving each place ten choices.** Zero is not allowed, so there are nine. Let them run `example-3`.
- **Dropping only the numbers that end in zero.** A zero can sit in the middle. Let them run `one-oh-one`.

## Prerequisites

- Multiplying choices: two places with 9 digits each give 9 × 9 numbers.
- Reading a number one digit at a time, from the left.
- A set, which keeps one copy of each value.
