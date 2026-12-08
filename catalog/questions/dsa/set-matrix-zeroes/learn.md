## Pattern

Read a fact about the whole grid first, then act on it in a second pass.

## Key insight

Each zero forces its whole row and column to zero. The first row and first column can store those facts, but only once their own zeros have been noted, because the markers overwrite those cells.

## Questions that lead there

1. What does one zero, on its own, force in the grid?
2. If you clear cells while you look for zeros, which cells could mislead you?
3. Where could you store "this row needs clearing" without another grid?
4. The first row and column hold markers. What do you lose when you write a marker into one of their cells?
5. So what should you record before you start writing markers?

## Traps

- **Forgetting the first row or column.** Ask: "Which cells were zero before you wrote any markers?" Let them run `first-row-trap`.
- **Scanning one row short.** Ask: "Does your loop visit the last row?" Let them run `last-row-trap`.
- **Clearing while searching.** Ask what a cell cleared early does to the zeros you look for later. Let them run `typical-mix`.

## Prerequisites

- Walking a grid with two nested loops.
- Using a set to remember which rows or columns were marked.
