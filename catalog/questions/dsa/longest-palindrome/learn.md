## Pattern

Count the items, then use as many whole pairs as you can, with one spare allowed in the middle.

## Key insight

Only the number of times each letter appears matters, not the order of the letters. A letter with an even count can be used completely as mirrored pairs. A letter with an odd count leaves one spare, and one spare can sit in the centre.

## Questions that lead there

1. Does the order of the letters in the string affect the answer?
2. For one letter with a count of 5, how many can you place as mirrored pairs?
3. Where can a single unpaired letter go in a palindrome?
4. How many unpaired letters can the centre take?
5. Are two capital letters and their small versions the same letter here?

## Traps

- **Dropping the centre.** A palindrome can have one letter with no partner in its middle. Let them run `odd-centre`.
- **Mixing cases.** Capital and small letters are different letters. Let them run `mixed-case`.
- **One centre for each odd letter.** Only one letter can sit in the centre, so the bonus is added once. Let them run `one-capital`.

## Prerequisites

- Counting items with a table.
- The shape of a palindrome: each letter matched by an equal letter mirrored on the other side.
