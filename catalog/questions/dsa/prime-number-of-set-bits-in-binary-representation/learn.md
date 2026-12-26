## Pattern

Work out one small fact about each number in a range, then look that fact up in a short list made once.

## Key insight

A number up to a million has at most 19 ones. So the only primes that matter are the eight up to 19, and the prime test becomes one look in a list.

## Questions that lead there

1. Show `question`. How many ones does 20 have? How many does 23 have?
2. Which of those two totals is prime?
3. How would you solve it with no cleverness at all? What would you do twice for 21 and 22?
4. What is the smallest number with three ones? Show `most-ones` at its first stage, then ask about four ones before going on.
5. So what is the most ones a number up to a million can have? Step `most-ones` to its end.
6. Which totals from 1 to 19 are prime? Is 1 one of them?
7. Now how do you check a total, without dividing? Show `check-each`, then step through it.
8. How would you count the ones of a number yourself, one binary digit at a time?
9. Could you use the number of digits instead of the ones? Show `digits-not-ones`, and ask what goes wrong at 23.

## Traps

- **Calling 1 a prime.** Ask: "1 has a single one. Should it count?" Let them run `one-alone`.
- **Leaving out the right end.** Ask: "Is the last number in the range?" Let them run `two-to-five`.
- **Counting digits instead of ones.** Ask: "How many ones does 524,289 have, and how many digits?" Let them run `bit-length-trap`.

## Prerequisites

- Writing a whole number in binary.
- Prime numbers up to 19.
