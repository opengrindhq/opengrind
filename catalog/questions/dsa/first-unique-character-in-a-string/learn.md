## Pattern

Count the occurrences of each item once, then read the items again and use the counts to answer the question.

## Key insight

Whether a letter is unique depends only on its total. So the total of every letter can be collected in one pass, and the position is found in a second pass that only looks at the table.

## Questions that lead there

1. How would you check one letter against the rest of the string?
2. How many times do you read each letter if you check every position separately?
3. What do you need to know about a letter to decide whether it is unique?
4. Can one pass gather that for every letter at once?
5. Once you have the totals, does the scan need to compare letters with each other?

## Traps

- **Checking only the neighbours.** Ask what happens when the other copy of a letter is far away. Let them run `neighbour-trap`.
- **Returning the last unique letter.** Ask which position the question wants. Let them run `last-unique-trap`.
- **Reading the string only once.** Check whether the second pass uses the totals. Let them run `mixed-repeats`.

## Prerequisites

- Arrays and indexes.
- Counting occurrences with a table, and reading characters by position.
