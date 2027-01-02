## Pattern

Dynamic programming along a row of columns: keep the least total for each digit the latest column could end as.

## Key insight

The next column only cares which digit the latest column ends as. So ten totals are enough, and each digit builds on the cheapest total that belongs to another digit.

## Questions that lead there

1. Show `question`. If every cell equals the one below it, what does a finished column look like?
2. How many cells must change to make one column all 4s?
3. What if each column just takes its cheapest digit? Show `alone`, then step through it. Which rule breaks?
4. What if we skip the digit the column before took? On this grid, what does the second column then pay?
5. How would you be sure to find the best choice? How many choices is that for six columns?
6. Say the latest column is all 4s. What does the next column need to know about the columns before it?
7. So which totals are worth keeping? Show `totals`, and stop after the first column is filled.
8. Which earlier total should each digit build on? Which one digit can't use it, and what does it use instead? Step on.
9. Why did the first column end as 2, when 1 was cheaper there?
10. Could a value above 9 ever do better than a digit?

## Traps

- **Settling each column alone.** Ask whether two neighbours may both pick the same digit. Let them run `one-row-pair`.
- **Taking the cheapest digit the last column didn't use.** Ask what that choice costs the next column. Let them run `example-4`.
- **Building on the cheapest total even when it has the same digit.** Ask which digit that total belongs to. Let them run `twos`.
- **Trying only the digits a column already holds.** Ask what the second column can become in a row of 3 and 3. Let them run `one-row-pair`.
- **Ruling out every digit used so far.** Only side-by-side columns must differ. Let them run `eights-and-twos`.

## Prerequisites

- Walking a grid by rows and columns.
- Counting how often each digit appears.
- Keeping a running best answer while moving along a list.
