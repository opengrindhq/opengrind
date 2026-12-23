## Pattern

Pick one row from each of several tables that share no key, and keep the picks where every pair passes a test.

## Key insight

Nothing links the tables, so start from every combination. Three names make three pairs, and each pair needs its own not-equal test. Passing two of the tests says nothing about the third pair. Names are compared exactly as stored, and every entry counts, even when two of them hold the same name.

## Questions that lead there

1. Pick Ada from north. Which reserve name is left for that choice, and then which south name? (picture: lists)
2. Does any column link a north row to a south row? If not, which south rows can Ada go with? (picture: every-choice)
3. How many choices do three lists of two names make, before any test? (picture: every-choice)
4. How many pairs can you make from three names? What must be true of each pair? (picture: tests)
5. A query tests north against south, and south against reserve. Would it stop Ada, Cy, Ada? (picture: two-tests)
6. Join the lists on entry_id. How many of the eight choices does that build, and are the valid ones among them? (picture: by-entry)
7. Ada, ada and ADA are all stored. What happens to the answer if you make them all small letters first? (picture: exact)
8. Kit has two entries in north. How many rows should come back for them, and what would DISTINCT do? (picture: twice)
9. When the first join has only the north and south names, which test can already run? (picture: early)

## Traps

- **Checking only two pairs.** The candidate tests each list against the next one, so north and reserve can match. Ask: "Pick the same name from north and from reserve. Which of your tests stops it?" Let them run `first-third-clash`.
- **Matching entry numbers.** The candidate joins the tables on entry_id, so most combinations are never built. Ask: "Does the number on a north entry tell you anything about a south entry?" Let them run `all-distinct`.
- **Tidying names before comparing.** The candidate folds case or cuts spaces, so different names look the same. Ask: "Are Ada and ada one name here, or two?" Let them run `case-and-space`.
- **Dropping repeated rows.** The candidate adds DISTINCT, so a name entered twice gives one row. Ask: "Kit has two entries in north. How many ways are there to pick a Kit?" Let them run `repeated-name`.

## Prerequisites

- Joining tables, with a short name for each one.
- Comparing two text values with `<>`.
- Combining tests with `AND` in `WHERE`.
- Sorting by several columns with `ORDER BY`.
