## Pattern

Count one side with a hash map, using a whole line of numbers as the key. Then each line of the other side needs one lookup.

## Key insight

A column doesn't care which rows it matches, only how many. Two lines are equal exactly when their keys, the whole lines in order, are equal. So count the rows by key once, and each column's lookup gives all its pairs together.

## Questions that lead there

1. Show `question`. What does it take for one row and one column to match?
2. Which columns could row 0 match?
3. How would you count the pairs with no cleverness at all? Show `compare`, then step through it.
4. Row 0 and column 1 hold the same numbers. Why was that pair crossed out?
5. How many pairs are there for a grid of 200 by 200? On which grid does every comparison run to the end?
6. Rows 1 and 2 are equal. What did we learn from comparing a column with the second of them?
7. What is the one number a column needs to know about all the rows?
8. How could you store the rows so that a column gets that number in one step? Show `lookup`, then step through its first three steps.
9. Now it is the columns' turn. What should a column add when its key is in the table, and what when it isn't? Step through the rest.
10. What must a key keep so that two different lines never share one?

## Traps

- **Checking only the ends.** Ask: "The first and last numbers match. Is that enough?" Let them run `ends-match-middle-not`.
- **Sorting the numbers in the key.** Ask what sorting throws away, and whether the question needs it. Let them run `reversed-pairs`.
- **Pairing each row only with the column of the same number.** Ask: "Can row 0 match column 1?" Let them run `two-by-two-all-equal`.
- **Adding 1 for a match, not the count.** Ask: "Two rows have this key. How many pairs does this column make?" Let them run `example-4`.
- **A text key with no separator.** Ask what the row 1, 11 and the column 11, 1 look like when their digits are joined.

## Prerequisites

- Reading a grid by rows and by columns.
- Maps from a key to a count, and what a lookup costs.
- Using a list of numbers as a key: a tuple in Python, text in Java and JavaScript.
