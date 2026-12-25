## Pattern

Work out one property of each item, here its digit count, and count the items that pass a test on it.

## Key insight

Dividing by 10 and dropping the remainder takes exactly one digit off. So the number of divisions it takes to reach 0 is the number of digits.

## Questions that lead there

1. Show `question`. Which of these numbers should count, and how did you decide?
2. Which ranges of numbers have an even number of digits? Is your list complete for every allowed number?
3. Show `forgotten-range`, then step through it. What did this code miss?
4. Could we count the digits without listing any ranges? What happens to 230 when you divide it by 10 and drop the remainder?
5. How many times can you do that before nothing is left? What does that number tell you?
6. Show `removals`, then step through it. What does the column where a row reaches 0 tell you?
7. When a number is finished, what do you check, and what has to start again for the next one?

## Traps

- **Forgetting the six-digit numbers.** Ask: "How many digits does the largest allowed number have?" Let them run `six-digit-numbers`.
- **Stopping while one digit is still left.** Every count is one short, so even and odd swap places. The first example still passes. Let them run `single-odd`.
- **Not starting the digit count again for each number.** Ask what the count holds when the second number begins. Let them run `two-digit-edges`.

## Prerequisites

- Integer division and remainders.
- A loop inside a loop.
- Telling whether a number is even.
