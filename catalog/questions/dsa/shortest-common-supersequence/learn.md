## Pattern

Dynamic programming over two strings: a table with a cell for every pair of endings, filled from the ends back to the start. Then a walk from the front that reads the answer out of the table.

## Key insight

One copy of a letter can serve both words, so the shortest answer is the one that shares the most letters in order. When the next letters match, write one for both. When they differ, write the one that leaves more to share. The table says how much that is for every pair of endings.

## Questions that lead there

1. Show `question`. What is an easy string that holds both words, even if it is too long?
2. Two words of 3 and 4 letters share nothing. How long is the shortest answer? What if two letters can be shared, in order?
3. Read both words from the front. If the next letters match, why is it safe to write that letter once?
4. If they differ, what happens if we write both? Show `write-both`, then step through it. Before the last step, ask which letter was wasted and why.
5. So we write only one of them. What would we need to know to pick the right one?
6. What should one cell of a table hold, if it is about what is left of each word?
7. Which cells does it read when the letters match? When they differ? What if a word has run out?
8. In what order must the cells be filled, so each one is ready when it is needed?
9. Show `table`, then step through it. Before each step, ask which case it is and what the cell will be.
10. Now the table is full. Show `walk` at its start. Which letter do we write first, and how does the table tell us?
11. Step through `walk`. Before each step, ask which letter comes next. At the end, ask why no shorter answer exists.

## Traps

- **Writing both letters on a mismatch.** Ask: "Could one of these letters match a later one in the other word?" Let them run `trap-cat-act`.
- **Joining the words where they overlap.** Ask: "Must the shared letters sit where the words meet?" Let them run `trap-abc-xbc`.
- **Missing the leftover letters.** Ask what is still unwritten when one word runs out. Let them run `short-inside-long`.
- **Filling the table from the front.** Ask which cells must be ready before this one can be worked out. Let them run `abcd-bdca`.

## Prerequisites

- Strings, and reading a letter by its position.
- Two-dimensional arrays and two nested loops.
- Subsequences: letters kept in their order, not always next to each other.
