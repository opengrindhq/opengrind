## Pattern

Read left to right and let each digit cancel the most recent letter that is still standing. Anything that needs "the most recent unmatched item" fits this shape.

## Key insight

A digit always takes the nearest letter to its left that is still standing. Letters that are standing are kept in order, so the nearest one is the last one kept. Removing it as soon as a digit arrives keeps the rest correct.

## Questions that lead there

1. Work `ab1c2d` by hand. Which letter does the first digit take, and why that one?
2. After the first digit takes its letter, which letter is nearest to the second digit?
3. Which data structure lets you find the most recent item and remove it in one step?
4. Does a digit ever need a letter that is to its right?
5. What should happen to a letter once a digit has taken it?

## Traps

- **Taking the letter on the right.** `ab1c-trap` shows the digit must take b, not c.
- **Dropping the digits and keeping the letters.** `aa11` needs both letters removed, not just the digits.
- **Stopping at the first letter.** `ab12` needs the second digit to take a, the next letter standing once b is gone.

## Prerequisites

- Strings and reading them one character at a time.
- Stacks: push, pop, and reading the top.
- Telling a digit from a letter.
