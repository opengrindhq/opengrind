## Pattern

Keeping the rows whose value is not a given one, when some rows have no value and must come back too.

## Key insight

A comparison with NULL is neither true nor false, and WHERE keeps only the rows where the test is true. So the empty cells vanish unless a second test asks for them.

## Questions that lead there

1. Shopper 3 has no row in this table. Which of the four shoppers should come back, and what decides it for each? (picture: wanted)
2. Run "referred_by is not 3" by hand on Bo, Di and Ed. What does it give for each? (picture: compare)
3. Ada's cell is NULL, a value we don't have. Can the database tell if that value differs from 3? (picture: compare)
4. WHERE keeps a row only when its test is true. Who is lost? (picture: compare)
5. We want a test that is true for Ada. What does "equals NULL" give on each row, and why? (picture: asking)
6. How is asking "is this cell empty?" different from comparing two values? (picture: asking)
7. How would you put the two tests together so that passing either one is enough? Check all four shoppers. (picture: either)
8. Which rows come out, and what would happen if two kept shoppers had the same nickname? (picture: answer)
9. Someone looks up each referrer's row and keeps the shopper when none is found. Who gets in by mistake? (picture: lookup)
10. Suppose you fill Ada's empty cell with a number first. Which number would go wrong, and why? (picture: filled)

## Traps

- **Writing only the not-equal test.** Every shopper with no referrer is lost. Ask: "Ada has no referrer. What does the test give for Ada?" Let them run `nobody-referred`.
- **Testing the empty cell with equals.** `= NULL` is never true, so nothing changes. Ask: "Can a value we don't have be known to equal anything?" Let them run `nobody-referred`.
- **Filling the empty cell with 3.** The shoppers nobody referred now look referred by shopper 3. Ask: "Who does that number say referred Ada?" Let them run `nobody-referred`.
- **Looking up the referrer's row.** The join finds nothing for an empty cell, and nothing for a referrer with no row, so it mixes them up. Ask: "What does the lookup give when shopper 3 has no row?" Let them run `one-shopper-from-three`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Joining two tests with OR.
- NULL marks a cell with no value.
- For the wrong turn only: a left join, which keeps a row even when it finds no match.
