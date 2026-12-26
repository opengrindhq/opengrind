## Pattern

Taking the digits of a number one at a time with a remainder and a division by 10, while a product and a sum are kept.

## Key insight

The remainder of `n` divided by 10 is always its last digit, and dividing by 10 without the remainder drops that digit. So one loop can use each digit in both results. The product starts at 1 and the sum at 0, because those values change nothing.

## Questions that lead there

1. Show `question`. What are the product and the sum of these digits, and what is the answer?
2. How would you do it with the number as text? How many times do you read each digit?
3. Without text, what do you get when you divide 82 by 10? Which part is a digit, and which part is still to do?
4. What should the product be before any digit is multiplied in? What about the sum?
5. What does one pass of the loop have to do? Show `one-pass-slowly`, then step through it.
6. How do you know that no digit was missed when the loop stops?
7. What does a 0 do to the product, and what does it do to the sum? Show `keep-the-zero`, then step through it.
8. Can you skip the 0? Show `skipped-zero`, then step through it.
9. The product is settled after a 0. Can the loop stop there? Show `stopped-early`, then step through it.
10. How many passes does the loop make for the largest `n`?

## Traps

- **Starting the product at 0.** Ask: "What is 0 times the first digit you take?" Let them run `one`, where the answer should be 0 and the code gives -1.
- **Skipping a 0.** Ask: "What does a 0 do to a product?" Let them run `zero-middle`.
- **Stopping at a 0.** Ask: "Which digits are not in the sum yet?" Let them run `zero-middle`.
- **Stopping one digit early.** Ask: "Which digit is still in the number when your loop ends?" Let them run `two-digits`.

## Prerequisites

- Remainder and integer division.
- Loops that run until a condition stops being true.
