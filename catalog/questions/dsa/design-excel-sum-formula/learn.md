## Pattern

Keep a formula, not its result. Work the value out when it is read, with a memo that lasts for that one read.

## Key insight

A formula cell must keep the names of its cells, because their values can change later. Nothing changes during one read, so each cell needs to be worked out only once in it.

## Questions that lead there

1. Show `question`. Why does the last call return more than the one before it, when nobody wrote to C3?
2. If C3 held the total as a plain number, what would the last call return?
3. So what must C3 keep? Show `follow`, then step through it.
4. A1 is named alone and again inside the range. How many times should C3 keep it?
5. A named cell can hold a formula too. How do you get its value? Why does that always end?
6. Show `again`, then step through it. Which boxes were worked out before in the same read?
7. What if every row names the cell above it three times, for 26 rows?
8. Can any cell change while one read is running? What does that let you keep?
9. Show `once`, then step through it. Why is there nothing under the second A2?
10. Between the two reads, A1 was set to 3. What would go wrong if the memo from the first read were still there?

## Traps

- **Storing the total instead of the names.** A later change never reaches the cell. Let them run `trap-formula-follows-cells`.
- **Counting a range by its corners.** The cell between them is missed. Let them run `trap-range-middle`.
- **Dropping a repeated name.** A cell named twice counts twice. Let them run `trap-duplicate-item`.
- **Leaving the old formula after a set.** The cell still shows the formula's total, not the new number. Let them run `set-replaces-formula`.
- **Keeping one memo for every read.** It goes on giving old values after a set. Let them run `chain-follows-change`.
- **Working every cell out again each time it is named.** The work triples at each row. Let them run `triple-chain`.

## Prerequisites

- Splitting a cell name such as B3 into its letter and its number.
- A dictionary from a name to a value.
- Recursion, and what makes it end.
