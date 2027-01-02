## Pattern

Kadane's algorithm on hidden numbers: count each 0 as 1 and each 1 as -1, then keep the best score ending at the current character and the best score seen so far.

## Key insight

Two substrings that end at the same place gain the same later characters, so whichever is ahead stays ahead. Only one needs keeping. If it scores below zero, drop it and start fresh.

## Questions that lead there

1. Show `question`. What is the score of the marked substring? Can a 1 ever belong in the best one?
2. If you read the string one character at a time, how does each character change the score? So what is a 0 worth, and a 1?
3. How would you find the best substring with no cleverness at all? Show `every-substring`, then step through it. What is reused along a row?
4. How many substrings is that for 10,000 characters?
5. Now read the grid by columns. What do all the substrings in one column share?
6. Take two substrings that end at the same place. Show `same-end` one stage at a time. What do the later characters do to the gap between them?
7. So when is the part in front worth carrying, and when should you drop it?
8. At each character, how many substrings are still worth scoring? Show `walk`, then step through it.
9. At place 3 of `walk` the character is a 1. Why carry on through it?
10. Once each column has one open substring, where is the answer?
11. What if the part in front scores exactly zero? Show `level`, then step through it.
12. What if there are no zeros at all? Show `only-ones`, then step through it.

## Traps

- **Resetting the score to zero.** Zero is the score of no characters, and a substring needs at least one. Ask: "What is the answer when every character is a 1?" Let them run `all-ones`.
- **Measuring only stretches of zeros.** Ask whether the best substring can contain a 1. Let them run `example-4`.
- **Never dropping the front.** Ask whether the best substring must begin at the first character. Let them run `recovering`.
- **Returning the last score.** The kept score can fall after its peak, so the best must be remembered apart. Let them run `zeros-then-ones`.

## Prerequisites

- Strings and a single pass over them.
- Adding negative numbers, and keeping a running total.
