## Pattern

Bucketing: put each item in the group its own number names, then read the groups in order.

## Key insight

Row + column is the same for every cell on a diagonal, so that sum names the cell's bucket. Rows are scanned from the top down, so each bucket holds its upper cells first. Reading it backwards gives the lowest cell first.

## Questions that lead there

1. Show `question`. Which cells share a diagonal, and which of them is read first?
2. Why does the diagonal with 1 and 2 have no cell from the middle row?
3. Step down a row and left a column. What happens to the row number, and to the column number? What stays the same?
4. So how could each cell say which diagonal it is on, and where in it? Show `sort-keys`, then step through it.
5. Why is the row negated in the sort?
6. What does the sort cost for `n` cells? Did we need to compare cells to know their diagonal?
7. What if each diagonal had a list of its own? Show `fill`, then step through it.
8. Stop where 1 joins bucket 2. What did the short row need from us?
9. In what order do the cells of one diagonal go into their bucket? Which one must come out first?
10. Show `read`, then step through it.
11. Can a cell ever need bucket 5 when there is no bucket 4 yet? Which cell was read before it?
12. What comes out if each bucket is read from the front? Show `top-first`.
13. What is lost if the loop stops at the width of the first row? Show `short-width`.
14. How many times is each cell touched?

## Traps

- **Reading each bucket from the front.** Ask: "Which cell of a diagonal comes out first?" Let them run `two-by-two`.
- **Taking the width from the first row.** Ask: "What if a row further down is longer?" Let them run `later-row-longer`.
- **Looking in every row for every diagonal.** The answers are right, but it is far too slow. Ask how many looks 100,000 rows of one cell take. Let them run `one-column`.

## Prerequisites

- Arrays whose rows have different lengths.
- Lists: adding at the end, and reading backwards.
