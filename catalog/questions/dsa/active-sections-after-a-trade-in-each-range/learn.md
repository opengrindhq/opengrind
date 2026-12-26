## Pattern

Work out each item's value once, repair the few items a query cuts, and look up the largest of the rest. A sparse table does the lookup: it stores the largest value for groups of one, two, four and more neighbours.

## Key insight

A trade gains the zeros on both sides of the block of ones it turns off. A query can only cut the zeros beside its first and last blocks. Every block in between keeps its stored gain, so one lookup gives the largest of them.

## Questions that lead there

1. Show `question`. What may a query change, and what does its answer count?
2. Show `one-trade`, then step through it. What does turning the block off cost in the end? What is the gain made of?
3. Could it be better to fill some other block of zeros in the second step? Which block of ones stands beside those zeros?
4. How would you answer one query with no cleverness? Show `scan`, then step through the first query.
5. Step through the second query. What is being read again? How many characters is that for 100,000 long queries?
6. What about a block's gain could you store before any query arrives?
7. Show `one-query` and stop when the query arrives. Which stored gains are now wrong? Step on to check.
8. Why can the blocks in between never lose a zero?
9. There may be thousands of blocks in between. What could you store about groups of neighbours? Show `groups`, then step through it.
10. The two green groups share a block. Why does that do no harm? Would it do harm if we wanted the sum?
11. Which blocks inside a query can't be turned off at all? Show `touching`, then step through it.
12. What if you forget to cut the zeros? Show `uncut`, then step through it.

## Traps

- **Counting zeros the query can't reach.** Ask: "Does the query cover all the zeros beside that block?" Let them run `cut-zero-run`.
- **Turning off a block that touches an end.** Ask: "Is there a zero on both sides of it, inside the query?" Let them run `ones-touch-ends`.
- **Counting only the ones inside the query.** Ask: "Whose ones does the answer count?" Let them run `example-3`.
- **Cutting on one side only.** When the first and last blocks are the same block, both of its sides can be cut. Let them run `example-1`.
- **Looking up the first and last blocks in the table too.** Their stored gains are not cut, so the result can be too large. The small tests can miss this. Let them run `sparse-blocks`.

## Prerequisites

- Splitting a string into blocks of equal characters.
- Binary search on a sorted list, for the first value above a bound.
- Ranges with both ends included.
