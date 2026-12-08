# Delete Columns to Make Sorted

Each column is its own question: does it read in order from top to bottom? Columns do not affect one another, so the grid can be checked one column at a time.

## Compare each column with its sorted copy

Build the column as a string and sort its letters. If the sorted string matches the column, every letter is no earlier than the one above it, so the column stays. Otherwise delete it.

This takes O(n log n) time for each column, so O(m × n log n) in total for m columns of n words, and O(n) extra space for the copy. It is correct, and it does more work than it needs to.

## Scan each column once (optimal)

Walk down each column from the second row. The first letter that falls below the one above it settles the column: count it and stop reading that column. If the walk reaches the bottom without a drop, the column stays.

Each letter is read at most once, so the time is O(n × m). The only extra memory is a counter, so the space is O(1).

## Walk through

Take the words bca, aab and cdd. Column 0 reads b, a, c. The second letter, a, is below b, so the column is deleted and the count is 1. Column 1 reads c, a, d. Again a is below c, so the count is 2. Column 2 reads a, b, d. Each letter is no earlier than the one above, so it stays. The answer is 2.
