## Pattern

Dynamic programming over prefixes. Read the columns from left to right, and keep a count for each prefix of the target.

## Key insight

A new column leaves every old way in place. It can also give a prefix its last letter. That adds the count for the prefix one letter shorter, as it was before this column, times the number of words that hold the letter here.

## Questions that lead there

1. Show `question`. Can you find two different ways to spell the target here? What makes them different?
2. If two words hold the same letter in a column, does it matter which one you take? So what is enough to know about a column?
3. Say the c comes from column 2. Where can the b before it come from? How many ways is that in all?
4. Show `add-again`, then step through it. What does one cell count? Why is it a sum times a number of words?
5. Look at two purple cells side by side. How much of the second sum was already in the first?
6. What could you keep, so that sum is never added again?
7. Show `running-counts`, then step through it to column 1. What does the new column add to each count, and what stays?
8. Where is each blue count, and why in the row above?
9. The code keeps only one row. Which prefix must change first? Show `shortest-first`, then step through it to column 1.

## Traps

- **Using one column twice.** Ask: "Can one column give both letters of aa?" Let them run `single-column-repeat`.
- **Thinking only repeated letters are at risk.** Ask: "Can one column hold both an a and a b?" Let them run `short-overlap`.
- **Counting a column once, however many words hold the letter.** Ask: "Two words hold an a here. How many ways is that?" Let them run `duplicate-rows`.
- **Forgetting the modulus.** Ask how large the count gets for forty letters over forty identical words. Let them run `mod-overflow`.

## Prerequisites

- Counting letters with an array of 26 numbers.
- When to multiply choices and when to add them.
- Taking remainders while adding and multiplying.
