## Pattern

Counting how often each name shows up across two columns, then keeping the names with the largest count.

## Key insight

Every swap names two members, and each of them counts. A name can sit in either column, so you must look at both columns before you count. Then keep every name that ties for the top, not just the first one.

## Questions that lead there

1. In the example, how many swaps is Ana in? List the row numbers where her name appears, in either column.
2. Does Eve ever send seeds? If you looked only at the sender column, would Eve be counted at all?
3. In row 3, which column holds Ana's name, and which column holds Dev's?
4. If you counted only the sender column, what would Ana's total be? Is that the number the statement asks for?
5. Ben and Cal share row 4. How many swaps is each of them in?
6. Suppose two members tie for the most swaps. What should the answer contain?
7. Think about a table with one swap. How many rows should come back, and why?

## Traps

- **Counting one column only.** They count only the sender side and miss members who only ever received seeds. Ask: Where does Yui's name sit in each row of this table, and does your count see it? Let them run `receiver-only-top`.
- **Combining names so repeats vanish.** They merge the two columns in a way that drops repeated names, so every count is one. Ask: How many swaps does Pim take part in, and does your list count all of them? Let them run `repeated-pair`.
- **Keeping only the first top row.** They sort the counts and take one row, so members who tie are lost. Ask: What if two members have the same count? Does your query return both? Let them run `tie`.

## Prerequisites

- Counting rows with GROUP BY and COUNT.
- Combining rows from two selects into one list.
- Finding the largest value in a set of counts.
- Comparing a count with a maximum in WHERE.
