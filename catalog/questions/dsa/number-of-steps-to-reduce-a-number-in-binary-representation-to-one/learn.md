## Pattern

Scan the binary digits from the right with one carry, and add up the steps each place costs.

## Key insight

Halving drops the last digit, so each digit is the last one exactly once. All it can pass to its left is a carry. So its steps depend only on the digit and the carry from its right, and the number never has to be built.

## Questions that lead there

1. Show `question`. What is this number in decimal, and what are the steps down to 1?
2. How can you tell from the binary digits whether a number is even?
3. Show `every-number`, then step through it. What does a halving do to the digits?
4. Which digits does adding 1 change? What reaches the digits further left?
5. With 500 digits, how much work is one step here? How much of it changes nothing?
6. A digit is the last one, and it may have a carry. What can the total be, and how many steps does each total cost?
7. Show `digit-by-digit`, then step through it. Once the carry is 1, can it go back to 0?
8. The scan stops before the leading digit. When is there still a step to pay, and why?

## Traps

- **Forgetting the final carry.** Ask what number is left when a carry reaches the leading 1. Let them run `binary-eleven`.
- **Counting a total of 2 as odd.** Ask what is written in that place when the total is 2. Let them run `binary-twenty-three`.
- **Using a 64-bit integer.** Ask how many digits fit. Let them run `binary-long-ones`.
- **Scanning the leading digit too.** The goal is 1, so that digit is never dropped. Let them run `binary-one`.

## Prerequisites

- Binary numbers, and what halving does to them.
- Adding 1 to a binary number, with a carry.
