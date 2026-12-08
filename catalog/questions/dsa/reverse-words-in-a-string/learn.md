## Pattern

Read the string from one end, cut out each word, and write the words back in a new order.

## Key insight

Only the spaces need care. A run of spaces counts as one gap, and the output must not start or end with one.

## Questions that lead there

1. What separates two words? Can two separators sit next to each other?
2. If you cut the string into words, what happens to the pieces between two extra spaces?
3. In what order do the words need to come out? Where could you read them in that order?
4. Which characters can the output start and end with?
5. How would you check a result for stray spaces?

## Traps

- **Splitting on one space.** Ask what the pieces look like between two spaces. Let them run `trap-double-space`.
- **Losing the first letter.** Ask what the loop does at position zero. Let them run `trap-first-letter`.
- **Trailing spaces.** Ask what the output ends with. Let them run `trap-tail-gap`.

## Prerequisites

- Strings as sequences of characters, and indices into them.
- Loops that walk a string from either end.
