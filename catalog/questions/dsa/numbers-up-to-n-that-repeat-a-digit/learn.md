## Pattern

Digit DP by subtraction: count the numbers that never repeat a digit, one place of `n` at a time, and take them away from `n`.

## Key insight

A number repeats a digit in many ways, but it avoids repeats in only one: every new digit is an unused one. How many are unused depends only on the place, so whole blocks are counted with one multiplication.

## Questions that lead there

1. Show `question`. Why does 44 count, and why doesn't 40?
2. How would you count them with no cleverness? Show `every-number`, then step through it.
3. How many numbers is that when n is a billion?
4. Look at the blue numbers in one full row. How many are there, and why is it the same in every row?
5. Which is easier to count with multiplication: the blue ones or the orange ones? If you had one count, how would you get the other?
6. Show `blocks` and step through it. What does each step paint? Which number has to be looked at by itself, at the end?
7. Now take a longer n, 353. If the first digit is 1, is the number below n? Show `fill`, then step through it. How many ways are there to fill the rest?
8. If the first digit is the same as n's, what do we ask at the second place?
9. Show `places` and step through it. At each place, which digits are blue, and what does each one add?
10. At the last place, n has a digit that is used already. What does that say about every number that still matches n? Do we add n itself?

## Traps

- **Forgetting n itself.** Every digit matched and none repeated, so one number is left uncounted. Let them run `boundary-is-distinct`.
- **Letting the first digit be zero.** That is a shorter number, counted by length already. Let them run `four-digits`.
- **Forgetting the shorter numbers.** The walk only counts numbers as long as n. Let them run `ninety-nine`.
- **Counting a used digit as a choice.** A smaller digit already used in front would repeat, so it is not a choice. Let them run `example-4`.
- **Walking on after a repeat.** Once n repeats a digit, every number that still matches it does too. Let them run `repeat-in-middle`.

## Prerequisites

- Reading a number as a string of digits.
- Multiplying choices: 9 ways, then 8 ways, makes 72.
- A set, or ten flags, for the digits already used.
