## Pattern

Digit DP: count numbers up to a limit one place at a time, keeping apart the ones that still match the limit and the ones already below it.

## Key insight

The first place where a number differs from `n` decides it. With a smaller digit there, every later place is free, so a whole block is counted with one multiplication.

## Questions that lead there

1. Show `question`. Which short numbers can you write with these digits?
2. How would you count them with no cleverness? Show `every-number`, then step through it. When is it safe to stop growing a number?
3. How many numbers is that with all nine digits and a limit of a billion?
4. Which numbers can you count without comparing them with `n` at all? How many are there of each length?
5. Show `first-difference` up to the numbers. For each one, which place tells you whether it is below `n`? Now show the place that decides.
6. Once a number has a smaller digit than `n`, how many ways can the rest be filled?
7. Show `walk` and step through it. At each place, how many digits are smaller, and what does each one add? Which numbers are still left to decide?
8. Every place matched. What is the one number left, and does it count?
9. What if a digit of `n` is not in the list? Show `stop`, then step through it.
10. Which two groups of numbers did we have to keep apart as we walked?

## Traps

- **Counting the matching digit as smaller.** It brings in numbers above n, and counts others twice. Let them run `all-digits-9`.
- **Forgetting n itself.** When every place matches, one number is left uncounted. Let them run `example-2`.
- **Forgetting shorter numbers.** They never meet the walk. Let them run `all-digits-10`.
- **Adding n after a missing digit.** No number matches n any more, so nothing after that place counts, and neither does n. Let them run `example-1`.

## Prerequisites

- Multiplying choices: two places with 3 digits each give 3 × 3 numbers.
- Reading a number one digit at a time, from the left.
