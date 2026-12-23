## Pattern

Filtering rows on two facts at once: the row is from the right year, and its amount is above zero.

## Key insight

WHERE looks at one row at a time, so one row must pass both tests by itself. A member with the right year on one row and a good amount on another does not count. "Positive" means above zero, so an exact zero fails, and so does a refund.

## Questions that lead there

1. What does one row of this table stand for, and which of these five members should be in the result? (picture: wanted)
2. Suppose we keep every row with revenue above zero. Who gets in by mistake, and which row let each of them in? (picture: amount-alone)
3. Now keep only the 2025 rows. Who is gone, and who still has to go? (picture: year-alone)
4. Could any member be in those rows twice? What in the table rules it out? (picture: year-alone)
5. Suppose we ask only that the revenue is not zero. Which member is wrongly kept? (picture: which-sign)
6. Suppose we ask for zero or more instead. Which member is wrongly kept now, and what must the test say? (picture: which-sign)
7. Member 3 passes the year test on one row and the amount test on another. Should either row be kept? (picture: same-row)
8. In what order do the kept rows come, and what does the question ask for? (picture: same-row)

## Traps

- **Leaving out the year.** A good amount from 2024 or 2026 brings a member in. Ask: "Which year is that amount from?" Let them run `other-year-only`.
- **Testing for not zero.** A refund bigger than the sales is not zero, so it gets in. Ask: "Is a total below zero positive?" Let them run `negative-in-target`.
- **Testing for zero or more.** A member with exactly zero gets in. Ask: "Is zero strictly greater than zero?" Let them run `zero-in-target`.

## Prerequisites

- Filtering rows with WHERE, which keeps a row only when its test is true.
- Comparing numbers: equal, not equal, greater than, and greater than or equal.
- Joining two tests with AND, and sorting a result with ORDER BY.
