## Pattern

Carry a small state through one pass. Here the state is a running remainder, updated once per digit, so the earlier digits are never read again.

## Key insight

A new digit makes the number ten times as large, plus the digit. Ten times a multiple of `m` is still a multiple of `m`, so it never changes what is left over. The old remainder and the new digit give the new remainder, and the prefix is a multiple of `m` when it is 0.

## Questions that lead there

1. Show `question`. What number does each row spell, and which are multiples of 7?
2. You know the number one row spells. How do you get the next row's number from it?
3. Show `whole`, then step through it. What happens to the number at every step?
4. How long is that number after 100,000 digits, and what does one division of it cost?
5. Take 17 as two full sevens and 3 left over. What is ten times each part?
6. Can twenty full sevens ever leave anything over? Show `sevens-stay`, one row at a time.
7. Which two numbers produced the new left over? So what do you need to carry to the next digit?
8. What should it be before the first digit, and why?
9. Show `update`, then step through it. Before each step, ask for the sum, how many rows fill, and what is left.
10. Compare its left over column with the one in `whole`. Why must they be the same?

## Traps

- **The newest digit alone.** Ask what the earlier digits add to the number. Let them run `last-digit-trap`.
- **The whole prefix in a 64-bit integer.** Ask how many digits it can hold. Let them run `two-to-the-64`.
- **A 32-bit integer for the sum, in C++ or Java.** Ask how large the remainder can be, and then ten times that. Let them run `ten-times-overflow`.
- **The character code in place of the digit.** Ask what the character for zero is worth as a number. Let them run `all-zeros`.
- **Staying at 1 after the first 1.** Ask whether a multiple of 7 stays one after another digit. Let them run `example-4`.
- **Treating zero as no multiple.** Ask what is left over when 0 is divided by 12. Let them run `zero-lead`.

## Prerequisites

- Place value: why a digit added on the right makes the number ten times as large, plus the digit.
- Remainders: what is left over after dividing, and the `%` operator.
