## Pattern

Count a hidden resource by counting the pieces that carry it, instead of building the whole product.

## Key insight

A trailing zero needs a 2 and a 5 together. Factors of 5 are the rarer of the two, so counting them is enough. Each multiple of 5 carries at least one, and each multiple of 25 carries another.

## Questions that lead there

1. Why does a trailing zero appear at all when you multiply whole numbers together?
2. Which of the two factors, 2 or 5, is rarer among the numbers from 1 to n?
3. How many factors of 5 does 10 have? How many does 25 have? How many does 50 have?
4. How many numbers up to 30 are multiples of 5? How many are multiples of 25?
5. Could you count the multiples of 25 the same way you counted the multiples of 5? What about 125?
6. When do you stop adding terms?

## Traps

- **Counting only the multiples of 5.** Ask: "How many factors of 5 does 25 have?" Let them run `trap-twenty-five`.
- **Stopping at the second power.** Ask: "What about 125? How many factors of 5 does it hold?" Let them run `trap-one-twenty-five`.

## Prerequisites

- Whole-number division.
- Prime factors of a number.
