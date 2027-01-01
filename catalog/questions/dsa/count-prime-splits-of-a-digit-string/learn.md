## Pattern

Count the ways to cut a string by its last piece, building each count from the counts of shorter beginnings.

## Key insight

Every cut has exactly one last piece. Take it away, and what is left is a cut of the digits before it. So for each last piece that is a prime with no leading zero, add the count for the digits before it. Each beginning is counted once and then only read.

## Questions that lead there

1. Show `question`. Which of 7, 07, 1 and 23 can be a piece?
2. Look at the first piece only. Which first pieces of `2357` are prime?
3. After you take one, what is left, and what question do you ask about it?
4. When no digits are left, how many ways is that? Why not 0?
5. Show `calls`, then step through it. Which position is counted twice, and which first pieces led there?
6. Now look at the last piece instead. Show `last-piece`, one group at a time. What is left when you cover the last piece?
7. Why is no cut counted twice, and why is none missed?
8. So which earlier counts does the count for the first `k` digits need?
9. In what order should you fill the counts, so each one you read is finished?
10. Show `boxes`, then step through it. Why does the prime 13 add nothing to the last box?
11. How many pieces get tested for 12 digits? What does one test cost?

## Traps

- **Letting a piece start with 0.** Ask: "What number does 07 turn into, and is it allowed here?" Let them run `leading-zero-trap`.
- **Calling 1 prime.** Ask: "What does your loop do when there is no divisor to try?" Let them run `single-one`.
- **Trying only a few small divisors.** Ask: "Which divisor shows that 1331 isn't prime?" It is 11. Let them run `palindrome-digits`.
- **Adding 1 for each prime last piece.** Ask: "How many cuts can end with this piece?" Let them run `example-3`.
- **Starting the count for no digits at 0.** Ask: "What does a piece that takes every digit add?" Let them run `single-prime`.

## Prerequisites

- Testing whether a number is prime by trying divisors up to its square root.
- Turning part of a string into a number.
- Counting by splitting into cases that don't overlap, and adding.
- A function that calls itself on a smaller part of its input.
