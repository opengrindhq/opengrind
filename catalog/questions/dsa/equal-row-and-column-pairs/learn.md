## Pattern

Turn each piece of data into a key that you can count, then match keys instead of comparing pieces one by one.

## Key insight

Two lists are equal exactly when their keys are equal. So count the keys of the rows once, and each column needs one lookup instead of a comparison with every row.

## Questions that lead there

1. What does it take for one row and one column to match?
2. How many pairs are there, and how long is each comparison in the worst case?
3. Can you say whether two whole rows are equal in one step?
4. If you know how many rows have each key, what does a column need to find?
5. Does the order of the numbers in a row matter for the answer?

## Traps

- **Matching ends are enough.** The middle numbers decide. Let them run `ends-match-middle-not`.
- **Sorting the numbers.** Sorting throws away the order, and the order is part of the match. Let them run `reversed-pairs`.
- **Only the matching positions.** A row can match any column, not just the one in the same place. Let them run `two-by-two-all-equal`.

## Prerequisites

- Lists and tuples as keys in a hash map.
- Counting with a map.
- Reading a grid by rows and by columns.
