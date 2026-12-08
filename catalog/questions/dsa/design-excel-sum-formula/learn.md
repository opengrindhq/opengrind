## Pattern

Keep a formula, not its result, and work the value out when it is read.

## Key insight

A formula has to keep the cells it names, because those cells can change after the formula is written. A read then adds them up, with each cell worked out once for that read, so every answer reflects the sheet as it is now.

## Questions that lead there

1. If you store the total of a sum as a plain number, what happens when one of the cells it names changes?
2. What does a cell need to remember so it can give its value at any later time?
3. A formula can name a cell that is also a formula. How much work does one read do then?
4. If a formula names the same cell twice, how many times should that cell count?
5. When a plain number replaces a formula, what should happen to the cells the formula named?

## Traps

- **Storing the total instead of the cells.** A later change does not reach the cell. Let them run `trap-formula-follows-cells`.
- **Counting a range by its corners.** The cells between the corners are missed. Let them run `trap-range-middle`.
- **Dropping a repeated cell.** A name that appears twice counts twice. Let them run `trap-duplicate-item`.
- **Keeping a plain number's old formula.** After a set, the old cells must stop feeding the cell. Let them run `set-replaces-formula`.

## Prerequisites

- Parsing a cell name such as `B3` into a row and a column.
- Recursion over a graph of cells, and why a memo can stop repeated work.
