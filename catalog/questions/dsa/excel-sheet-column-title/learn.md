## Pattern

Writing a number in a base, where the digits start at one instead of zero.

## Key insight

With letters for digits, there is no zero digit. Subtract one before each remainder, so the digits always land in A to Z, and reverse the result, since the loop finds the last letter first.

## Questions that lead there

1. What name does column 26 have, and what does the remainder give when you divide 26 by 26?
2. Why does the remainder fail for 26 but not for 25?
3. How many letters does column 52 have, and which letter comes first?
4. In what order does the loop find the letters?
5. What single step fixes the zero remainder?

## Traps

- **Zero remainder.** Ask what letter a remainder of zero stands for. Let them run `multiple-of-26`.
- **Backwards name.** Ask which letter the loop found first, and where it sits in the name. Let them run `two-letter-end`.
- **Large columns.** Ask how many letters the biggest column needs. A loop that stops after two or three letters fails `max-column`.

## Prerequisites

- Division and remainders on whole numbers.
- Building a string from characters.
