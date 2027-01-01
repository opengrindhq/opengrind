## Pattern

Count by where things end: group the substrings by their last position, and settle each group with one look.

## Key insight

Tens are always divisible by 5, so only the last digit can leave anything over. All substrings ending at a 0 or a 5 count, and there is one for each start.

## Questions that lead there

1. Show `question`. Name two substrings of `2605` that are divisible by 5, and one that isn't.
2. How would you find them all with no cleverness? Do you need the whole number, or only what is left over after dividing by 5?
3. Show `every-substring`, then step through it. When a digit is added, how does the old remainder give the new one?
4. At the last step, read down each column. What do you notice?
5. What do all the substrings in one column share?
6. Show `rows-of-five` with the tens only. Can tens ever leave anything over? Now show the ones.
7. So which last digits make a number divisible by 5?
8. If the digit at position 3 is a 5, how many substrings ending there count?
9. Show `count-by-end`, then step through it. Why does each step settle a whole column?

## Traps

- **Adding 1 for each 0 or 5.** Ask: "Which substrings end at that digit?" Let them run `one-five-pair`.
- **Adding the position, not the position plus one.** Ask which substring ending there was left out. Let them run `single-zero`.
- **Looking only for 5.** Ask whether 10 is divisible by 5. Let them run `ten`.
- **Counting equal texts once.** Ask whether two zeros at different positions are one substring. Let them run `four-zeros`.
- **Skipping substrings that start with a zero.** Let them run `leading-zeros`.
- **A 32-bit total.** In C++ or Java, let them run `all-zeros-large`.

## Prerequisites

- Walking a string by position.
- The remainder after a division.
