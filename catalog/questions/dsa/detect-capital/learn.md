## Pattern

Count one kind of thing in a word, then check the count against the few shapes that are allowed.

## Key insight

The accepted shapes are all capitals, no capitals, or one capital at the front. A count of capitals tells you which shape is possible. Only a single capital needs a second check, for its position.

## Questions that lead there

1. Write three words, one for each shape. What do the capitals look like in each?
2. If a word has one capital, where may it sit?
3. If a word has no capitals, or only capitals, does its position matter?
4. Which number tells you the most about the shape?
5. What is the one case that still needs a position check?

## Traps

- **Accepting a single capital anywhere.** Ask: "Where may the one capital sit?" Let them run `lone-capital-inside`.
- **Insisting on a capital first letter.** Ask whether an all-lower-case word is allowed. Let them run `all-lower-word`.
- **Checking only the first letter.** Ask what happens to a word with two capitals at the start. Let them run `two-caps-then-lower`.

## Prerequisites

- Reading a string one letter at a time.
- Telling capital letters from lower-case letters.
- Simple counting.
