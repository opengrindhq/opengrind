## Pattern

Count how many ranges cover each position, by recording only where each range starts and where it has ended.

## Key insight

A query lowers a position at most once. So a position can reach 0 exactly when at least as many queries cover it as its number. Those counts change only where a query starts or has just ended.

## Questions that lead there

1. Show `question`. Look at position 0 on its own. Which queries can lower it, and how far does it have to come down?
2. A query covers a number that is still above 0. Can lowering it ever hurt?
3. So how would you answer this with no cleverness at all? Show `take-ones-off`, then step through it.
4. How many steps is that for 100,000 queries that each cover 100,000 positions?
5. Now read down one column of the finished picture. What is the one fact about a position that decides whether it can reach 0?
6. Walk along the positions from left to right. Where does the number of covering queries go up? Where does it go down?
7. What if each query writes only those two changes? Show `two-writes`, then step through it.
8. A query ends at `r`. Why is its 1 taken off at `r + 1`? Where does that go when `r` is the last position?
9. How do you get the count at every position back from the changes? Show `count-the-covers`, then step through it.
10. When can you stop early, and what do you return if you never do? Show `every-position-passes`.

## Traps

- **Ending a query one position early.** Ask: "Is position r itself still covered?" Let them run `trap-end-inclusive`.
- **No box after the last position.** Ask: "Where does a query that reaches the end write its second change?" Let them run `single-true`.
- **Letting a number drop below zero.** Ask: "What should a query do with a number that is already 0?" Let them run `zeros-only`.
- **Asking for exactly enough queries.** Ask: "Does a query have to lower every position it covers?" Let them run `duplicate-queries`.
- **Comparing only the totals.** Ask: "Can a spare query at one position help another?" Let them run `uncovered-middle`.

## Prerequisites

- Running totals over an array.
- Reading a range with both ends included.
