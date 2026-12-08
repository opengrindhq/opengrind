## Pattern

Finding pairs of linked rows that share enough common neighbours, and keeping only the pairs that reach a threshold.

## Key insight

Each friendship can be stored once, or twice in either order. Put every friendship in both orders first. Then a pair of friends has one clean list of shared friends to count, and a shared friend counts once however many rows mention them.

## Questions that lead there

1. In the example, list every friend of pupil 1 by hand. Then do the same for pupil 2.
2. Which pupils are on both of those lists? How many are there?
3. Is the friendship between pupil 1 and pupil 2 stored once, or more than once? Which rows show it?
4. If the row (2, 1) were added as well, would your count of shared friends for this pair change? Would your list of pairs change?
5. Take pupil 3 and pupil 4. Which friends do they share? Are they friends with each other, and does the statement care?
6. A pair shares exactly three friends. Does the statement keep it or drop it?
7. Once your friend list is built, how many rows should one friendship contribute to the count?

## Traps

- **Counting a friendship twice.** They count the rows as stored, so a friendship listed both ways shows up twice. Ask: What happens to the pair of pupils 1 and 2 if the row (2, 1) also exists? Let them run `both-directions`.
- **Stopping one short.** They keep only pairs with more than three shared friends. Ask: What does the statement do with a pair that shares exactly three? Let them run `exactly-three`.
- **Lowering the bar.** They keep pairs that share two friends. Ask: What is the smallest number of shared friends that qualifies? Let them run `two-in-common`.
- **Forgetting the friendship.** They pair any two pupils who share enough friends. Ask: Must the two pupils in a pair be friends with each other? Let them run `not-friends`.

## Prerequisites

- Reading a table of linked pairs, one row per link.
- Joining a table to itself on a shared column.
- Grouping rows and counting the groups.
- Using a threshold in a test on a count.
