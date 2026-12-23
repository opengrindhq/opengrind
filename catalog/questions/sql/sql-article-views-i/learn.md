## Pattern

Matching two columns at once across two tables, then listing each match's owner once. The running example is a zine with three pieces and five visits. Writer 3 opened their own piece twice and writer 1 once. Writer 2 opened only writer 1's piece. Reader 4 has written nothing.

## Key insight

A visit counts only when its reader wrote the piece it opened. The visit holds the reader and the piece holds the writer, so pair them on the piece first, then compare the two people. What is left is one row for each self-visit, so each writer must still be listed once.

## Questions that lead there

1. Look at the two tables (picture: two-tables). Which visits show a writer opening their own piece? How did you check one of them?
2. Suppose we list every writer whose id appears among the readers (picture: person-only). Which writer should not be there, and whose piece did that writer open?
3. A visit row has no writer on it. Which column leads from the visit to the writer of the piece (picture: match-piece)? How many rows does each visit give?
4. Now the reader and the writer are on one row (picture: same-person). Which rows do we keep, and why do the others fail?
5. Writer 3 is on two of the rows we kept (picture: once-each). Why? What must happen to the rows before we return them, and in what order should they come out?
6. Start from the pieces instead (picture: piece-check). What yes-or-no question would you ask of each piece? Could a writer still come out twice?

## Traps

- **Reading other writers' pieces.** They match the person and forget the piece. Ask: "Writer 1 opened piece 41, which writer 2 wrote, and never opened piece 40. Does that show writer 1 opening their own work?" Let them run `cross-writer-view`.
- **Repeated self-visits.** They return a row for each self-visit. Ask: "How many times did writer 5 open their own piece, and how many rows come back?" Let them run `repeat-views`.
- **Listing every writer.** They return everyone who has a piece. Ask: "Writer 4 wrote a piece. Did writer 4 ever open it?" Let them run `no-self-view`.

## Prerequisites

- Joining two tables on a shared column.
- Putting two conditions in `ON` with `AND`.
- Removing repeated rows from a result.
- Sorting a result with `ORDER BY`.
