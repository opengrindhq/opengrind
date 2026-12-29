## Pattern

Rounding to the nearest multiple, one independent part at a time.

## Key insight

A repeated digit is worth 17 times that digit, so the allowed values are 17 apart. Adding 8 and dividing by 17, with the remainder dropped, gives the closest one.

## Questions that lead there

1. Show `question`. What does each pair of hex digits stand for, and what is `8D` as a number?
2. How many colors could be the answer, if you tried them all?
3. If you change only the red pair, which parts of the distance change? What does that let you do?
4. What number is a digit written twice worth? How far apart are two neighbours?
5. How would you find the closest value for one channel with no cleverness? Show `try-all`, then step through it.
6. In the blue column, why is row 7 closest when the pair starts with a 6?
7. The values are evenly spaced. How do you round a price to the nearest ten? What is the same here?
8. Show `add-eight` at the start. Which numbers in a column are nearer the next column's top?
9. What single number can you add so exactly those cross into the next column? Now step through it.
10. Can a number ever sit exactly halfway between two allowed values?

## Traps

- **Rounding down.** Dividing by 17 without adding 8 always picks the value below. Let them run `truncation-trap`.
- **Doubling the first digit.** Ask how far 6F is from 66, and how far from 77. Let them run `example-2`.
- **Adding 9 instead of 8.** A number 8 past an allowed value then rounds up when it should round down. Let them run `zero-near`.
- **Writing one digit for zero.** The number 0 turned into hex is one character, and the pair needs two. Let them run `zero-black`.
- **Small letters.** Many languages write hex in small letters by default. Let them run `typical-abcdef`.

## Prerequisites

- Reading a two-digit hex number.
- Whole-number division, where the remainder is dropped.
