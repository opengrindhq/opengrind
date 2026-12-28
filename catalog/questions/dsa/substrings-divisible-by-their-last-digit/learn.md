## Pattern

Fix the end, then count the starts that work. Prefix remainders do the counting, one table for each kind of divisor.

## Key insight

The last digit fixes what we divide by. Either the last few digits decide, or two prefixes with equal remainders cancel.

## Questions that lead there

1. Show `question`. What do we divide this substring by? What if it ended one digit later?
2. How would you count them with no cleverness at all? Show `every-substring`, then step through it.
3. How many substrings is that for 100,000 digits?
4. Look down the columns. Which last digits give nothing but zeros? Why?
5. For a last digit of 4, which digits can you ignore? And for 8? Show `last-digits`, then step through it.
6. What do 10, 100 and 1000 leave when you divide them by 9? So what can stand in for the whole number?
7. How do you get a substring's digit sum from two prefixes? When is it a multiple of 9?
8. So what should you count as you walk? Show `digit-sums`, and stop at the 9. Then ask what a 6 needs.
9. Why doesn't the same sum work for 7? What does 10 leave by 7?
10. What could you multiply 10 by, to leave 1 by 7? Show `seven-weights`, then `weighted-sums`, and stop at the 7.

## Traps

- **Checking 8 with two digits.** Ask: "Is 100 a multiple of 8?" Let them run `eight-window`. It returns 7, not 5.
- **Forgetting the empty prefix.** Ask which earlier prefix a substring from the first digit needs. Let them run `single-seven`. It returns 0, not 1.
- **Raising the counter before reading it.** Then a prefix matches itself, an empty substring. Let them run `single-seven`. It returns 2, not 1.
- **Using plain prefix values for 7.** The front part grows ten times with each digit, so it doesn't cancel. Let them run `seven-and-nine`. It returns 2, not 4.
- **Skipping substrings that start with a zero.** Let them run `zero-heavy`. It returns 3, not 11.
- **A total in 32 bits.** Ask how many substrings 100,000 ones have. Let them run `max-size-ones`.

## Prerequisites

- Remainders: adding, subtracting and multiplying before taking one.
- Prefix sums, and counting earlier prefixes in a table.
