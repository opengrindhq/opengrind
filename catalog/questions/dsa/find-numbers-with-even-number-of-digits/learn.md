## Pattern

Work out one property of each item, here its digit count, and count the items that have an even value of it.

## Key insight

Removing the last digit of a number is one step, and it leaves a number with one digit fewer. Counting the steps until nothing is left gives the number of digits, and checking that count for evenness settles each number.

## Questions that lead there

1. How do you get the last digit of a number?
2. What does removing that digit do to how many digits are left?
3. How many times can you do that before nothing is left?
4. Which of your counts are even, and how do you check?
5. Once you know a number's count, what do you do with it?

## Traps

- **Forgetting the six-digit numbers.** Ask: "How many digits does the largest allowed number have?" Let them run `six-digit-numbers`.

## Prerequisites

- Integer division and remainders.
- A loop that runs until a condition stops being true.
- Telling whether a number is even.
