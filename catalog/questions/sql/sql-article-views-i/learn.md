## Pattern

Matching rows that refer to the same person, then listing each person once.

## Key insight

A visit counts only when the reader and the writer of the opened piece are the same person, and the visit is to that piece. Matching on the person alone lets other writers' pieces in.

## Questions that lead there

1. In the example, which writers should be listed? Name one and say which visit shows it.
2. Writer 2 opened piece 10 and piece 11. Which of those visits should count for writer 2, and why?
3. Writer 3 wrote piece 12. Does any visit show writer 3 opening it?
4. Writer 1 opened piece 12 on 3 March. Who wrote piece 12, and does that visit count for writer 1?
5. If a writer opened their own piece on two different days, how many rows would show that writer before you list each writer once?
6. How would you pair each visit with the piece it opened, so you can compare the reader with the writer?
7. Once each visit is paired with its piece, which pairs have the same reader and writer? What is left to do before you return the list?

## Traps

- **Reading other writers' pieces.** They keep a writer who only opened somebody else's work. Ask: "Writer 1 opened piece 41, which writer 2 wrote, and never opened piece 40. Does that show writer 1 read their own work?" Run `cross-writer-view`.
- **Repeated self-views.** They list a writer once for each time they opened their own piece. Ask: "How many times did writer 5 open their own piece, and how many rows come back?" Run `repeat-views`.
- **Writers who never read their own work.** They list every writer who has a piece. Ask: "Writer 4 wrote a piece. Did writer 4 ever open it?" Run `no-self-view`.
- **Nothing to report.** They invent a row when the answer is empty. Ask: "If no writer ever opened their own piece, what should the result show?" Run `pieces-unread`.

## Prerequisites

- Joining two tables on a shared column.
- Comparing two ids in one row with AND.
- Removing duplicate rows from a result.
- Sorting a result with ORDER BY.
