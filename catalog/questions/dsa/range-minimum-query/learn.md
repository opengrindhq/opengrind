## Pattern

Work done once before the queries. Store the smallest value of every block whose length is a power of two, then answer each range from two blocks. This is a sparse table.

## Key insight

Two blocks may overlap without harm, because reading a value twice can't change the smallest. So two blocks of one length cover any range.

## Questions that lead there

1. Show `question`. What does one query ask for, and is the value at its right end part of it?
2. How would you answer the queries with no cleverness at all? Show `scan`, then step through it.
3. Look down one column of the finished picture. What work was repeated?
4. The list never changes. What could you work out before the first query? Would storing every range be too much?
5. Suppose the smaller of every two neighbours is stored. How do you answer a query over three values? Show `overlap`, one stage at a time.
6. One value was in both pairs. Why is that fine here, and would it be fine for a sum?
7. Pairs can't cover five values with two reads. Which other lengths would you store?
8. How do you get a block of four without reading four values? Show `build`, then step through it.
9. A query has some length. Which stored length do you pick, and where does each of the two blocks start? Show `lookup`, then step through it.
10. Why can the two blocks never leave a gap between them?

## Traps

- **Starting the second block one index early.** It must end at the right end of the query, so its start is the right end minus the length, plus one. Ask which index the block ends at. Let them run `min-at-right-trap`.
- **Joining the wrong halves.** The second half starts half a block later, not one index later. The two agree for pairs and differ from blocks of four on. Let them run `falling`.
- **Leaving out the right end in the plain scan.** Both ends are included. Let them run `min-at-right-trap`.
- **Starting the best at zero.** Every value is at least one, so zero always wins. Start from the first value of the range. Let them run `example-2`.

## Prerequisites

- Arrays, and finding a minimum in one pass.
- Powers of two, and finding the largest one that is at most a given number.
- Filling a grid line by line from the line before.
