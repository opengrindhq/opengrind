## Pattern

Count over the columns from left to right, keeping a count for each prefix of the target.

## Key insight

Each column can supply at most one letter of the target. If the longer prefixes are updated first, the count for a shorter prefix still shows its value from before this column, so nothing is counted twice.

## Questions that lead there

1. How many ways are there to spell one letter? How many for two?
2. Once the first letter is picked, which columns can the second letter come from?
3. Going through the columns in order, what does each column add to the counts so far?
4. In what order must the counts change so that a column is used only once?
5. What is the count for the whole target at the end?

## Traps

- **Reusing a column.** Ask whether one column can give two letters in a row. Let them run `single-column-repeat`.
- **Forgetting the modulus.** Ask what the count is for forty letters over forty identical words. Let them run `mod-overflow`.

## Prerequisites

- Counting letters in columns with arrays or a map.
- Reading a count as a sum of products: the ways for the first letter times the ways for the next.
