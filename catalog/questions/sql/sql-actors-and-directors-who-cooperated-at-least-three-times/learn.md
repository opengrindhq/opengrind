## Pattern

Counting how often two names appear together, then keeping the pairs that reach a set number.

## Key insight

Each pair is a unit of its own. Count the pieces inside each pair first, and only then ask whether the count is big enough. One soloist with three conductors is three pairs, not one.

## Questions that lead there

1. In the example, how many pieces did Ana and Lu perform together? Count them by hand from the table.
2. Which pairs in the example have fewer than three pieces? Should any of them appear in the answer?
3. Cia and Mo share two pieces. What does the statement say about a pair with two?
4. Ben has one piece with Lu and one with Mo. If you counted Ben's pieces without looking at the conductor, what total would you get? Is that the count for any single pair?
5. How would you turn the rows for each pair into one line that carries a single count?
6. Once each pair has its count, which test decides whether the pair is in the answer? Is a count of exactly three in or out?
7. In what order should the pairs come out, and which column breaks a tie between two soloists?

## Traps

- **Counting by soloist alone.** They add up a soloist's pieces under every conductor. Ask: If Ivo worked with three different conductors, how many pairs is that? Run `soloist-many-conductors`.
- **Testing for more than three.** They read three or more as more than three. Ask: Is a pair with exactly three pieces in the answer? Run `exactly-three`.
- **Letting two pieces through.** They set the threshold at two. Ask: What does the statement say a pair with two pieces gets? Run `two-pieces`.

## Prerequisites

- Grouping rows by one or more columns.
- Counting the rows in each group.
- Filtering with a test on a count.
- Reading a result with two names on each line.
