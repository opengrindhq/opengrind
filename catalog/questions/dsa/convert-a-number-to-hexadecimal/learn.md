## Pattern

Writing a number in another base, one digit at a time, last digit first.

## Key insight

Take out the full sixteens. What is left over is the last digit, because full sixteens only add to the places on its left. The count of full sixteens is the next number to write. A negative number is first turned into the positive number with the same 32-bit pattern, and then nothing else changes.

## Questions that lead there

1. Show `question`. Why is ten written `a`, and sixteen written `10`?
2. You could count up in hex until you reach the number. How many steps can that take?
3. How many full sixteens are in 255, and how many are left over?
4. Could the full sixteens ever change the last digit? Why not?
5. Show `full-sixteens`, then step through it. Before each step, ask what is still to write.
6. Four bits make one hex digit. How many digits can 32 bits need?
7. Show `count-back`. Before the third row appears, ask what comes one below eight zeros.
8. Read as a plain positive number, how far is the all-f pattern from -1? Is it the same distance for -2?
9. Show `last-digit-first`, then step through it. Which bits does each step read, and which does it drop?
10. The first digit found for -15 is 1. Where does it go in the answer?
11. What does your loop write for zero?
12. Show `minus-sign`. Ask what adding 15 to the right pattern should give.

## Traps

- **A minus sign for a negative number.** Ask what the statement says about negative numbers. Let them run `trap-minus-fifteen`: the answer is fffffff1, not -f.
- **Nothing for zero.** Ask how many times the loop runs when the number is 0. Let them run `zero-input`: the answer is 0, not an empty text.
- **Returning the digits in the order found.** Ask where the first digit found belongs. Let them run `example-2`: it gives 0fffffff, not fffffff0. On `example-1` both orders read the same, so it hides this slip.

## Prerequisites

- Division with a remainder.
- Place value: what each digit of a number is worth.
- Bits: a number stored as a row of zeros and ones.
