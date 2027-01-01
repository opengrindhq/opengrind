## Pattern

Greedy: every item weighs the same, so give out the cheapest places first and count how many there are at each cost.

## Key insight

Each letter is typed once, so only the places matter. There are eight keys, so eight places at each number of pushes. With positions from 0, the letter at position `i` costs `i // 8 + 1` pushes.

## Questions that lead there

1. Show `question`. How many times is each letter of this word typed?
2. So does it matter which letters get the cheap places?
3. What does a letter's cost depend on, the key or its place on the key?
4. You have one letter in hand and some keys already hold letters. Which key would you pick? Show `emptiest`, then step through it.
5. At the last step, why can't the ninth letter cost one push?
6. Could any other layout type these nine letters in fewer than ten pushes?
7. In what order did the places fill up? Did that depend on the letters?
8. How many letters fit in each row? Now show `rows-of-eight`, then step through it.
9. Pick a letter in the second row. How do you get its pushes from its position number?
10. Could a letter in the last row move up to a cheaper one?

## Traps

- **Seven keys instead of eight.** Ask them to count the keys from 2 to 9. Let them run `eight-letters-trap`.
- **Counting positions from 1 in the formula.** Ask what the eighth letter costs. Let them run `eight-letters-keyboard`.
- **Stopping at two pushes.** Giving every letter after the eighth two pushes works until the word passes 16 letters. Ask what the 17th letter costs. Let them run `example-3`.
- **Sorting the letters first.** It isn't wrong, only wasted work. Ask what changes if two letters trade places.

## Prerequisites

- A single pass over a string.
- Whole-number division, and positions that start at 0.
