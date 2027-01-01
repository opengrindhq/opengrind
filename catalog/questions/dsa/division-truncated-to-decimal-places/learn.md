## Pattern

Simulating division by hand: one digit per pass, carrying only the remainder.

## Key insight

Once a digit is written, the rest of the answer depends only on what is left over. Ten times the leftover, divided by `y`, gives the next digit and the next leftover.

## Questions that lead there

1. Show `question`. Why can't you divide two floating point numbers and print the result?
2. What does integer division give you for 22 ÷ 7, and which part is missing?
3. Make 22 ten times larger and divide again. Which digit is new? Show `grow`, then step through it.
4. What happens to the number in the first column when `n` is 10,000? How much of each result did you know already?
5. 7 fits into 22 three times. How much of the 22 is used up, and how much still has to be divided?
6. What is that leftover worth in the next place down? Show `leftover`, then step through it.
7. Why can the next digit never be 10 or more?
8. What happens to the later digits when nothing is left over? Ask them to try 5 ÷ 4 with five digits.
9. When do you decide on the minus sign, and why not before the digits?

## Traps

- **Rounding the last digit.** Formatting a decimal to n places rounds it. Let them run `round-trap`, then `nines-round`.
- **Stopping when nothing is left over.** The zeros at the end go missing. Let them run `exact-finish`.
- **A minus sign on zero.** Ask: "Which digits did you keep?" Let them run `small-negative-zero`.
- **Taking the sign from x alone.** The divisor can be the negative one. Let them run `negative-divisor`.
- **Dividing the negative numbers directly.** In Python, -7 // 2 is -4, so the whole part is wrong. Let them run `example-3`.
- **Scaling by a power of ten in 64 bits.** The number overflows after a dozen digits or so. Let them run `long-repeat`.

## Prerequisites

- Integer division and remainder.
- Place value: one of anything is ten of the next place down.
- Building a string piece by piece.
