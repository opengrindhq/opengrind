## Pattern

Precomputing: do the work every query shares once, then answer each query with one lookup.

## Key insight

The copies of x sit in the same places for every query. Write their indices down once, from left to right, and copy q is entry q - 1.

## Questions that lead there

1. Show `question`. What does query 3 ask for here, and what should query 4 get?
2. How would you answer one query with no cleverness at all?
3. Now there are five queries. Show `scan`, then step through it. What does each new row repeat?
4. How many reads could that be for 100,000 numbers and 100,000 queries?
5. Look down the green cells. Does a copy of x ever move between queries?
6. So what could you write down before the first query? Show `collect`, then step through it.
7. Why are the indices already in order when the walk ends?
8. Query 1 wants the first copy. Which entry is that? Show `answer`, then step through it.
9. How do you know, without reading any entry, that a query must get -1?

## Traps

- **Reading entry q.** Queries count from 1 and entries from 0. Ask which copy query 1 wants. Let them run `first-query-off`.
- **Refusing the last copy.** Checking that q is less than the count turns away a copy that exists. Ask what query 3 should get when there are three copies. Let them run `several-copies`.
- **No length check.** Ask what happens when a query asks for more copies than there are. Let them run `queries-past-end`.
- **Searching again for each query.** The answers are right, but the long tests are too slow. Let them run `one-match-long`.

## Prerequisites

- Lists, indices that start at 0, and adding to the end of a list.
- A single loop over a list.
