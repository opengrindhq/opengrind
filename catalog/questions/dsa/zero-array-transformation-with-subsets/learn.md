## Pattern

Subset sum, solved separately for each position: keep every amount the queries so far can take off, as a table of marks and then as a bitset.

## Key insight

A query may lower any positions in its range, so the choice at one position never limits another. Each position alone asks whether some of the queries that cover it add up to exactly its number.

## Questions that lead there

1. Show `question`. Which positions can the first query lower? Does it have to lower all of them?
2. What goes wrong if it does? Show `forced`, then step through it.
3. If a query lowers position 0, does that change what it can do at position 1?
4. So what is the question for one position alone?
5. With no query, how much can a position lose? After one query that takes 3, which amounts are possible?
6. Do we need to remember which queries were used, or only the amounts? Show `sums` at its start.
7. A new query can be skipped or used. What does each do to the marks in the row above? Step through `sums`.
8. After query 3, position 1 was covered by a 3 and a 1. Why can't it lose 2?
9. When do we stop, and why do all positions have to be ready at the same count?
10. Could one row be updated in place? In which order? Let them guess, then step through `up`, then `down`.
11. Every mark moves by the same distance. Can we move the whole row at once? Show `bits`, then step through it.

## Traps

- **Lowering the whole range.** Ask whether the query must touch a position that is already zero. Let them run `partial-range-trap`.
- **Visiting the amounts from small to large.** Ask which query marked the box they just read. Step through the picture that goes up, then let them run `query-used-once`.
- **Checking only that the queries add up to enough.** Ask whether a query that takes 2 can take only 1. Let them run `query-overshoots`.
- **Starting the check after the first query.** Ask how many queries an array of zeros needs. Let them run `all-zero-two-queries`.

## Prerequisites

- Lists and nested loops.
- Reading a small table where each row is made from the one above.
- Binary numbers, a left shift and an OR, for the last approach.
