## Pattern

A share for each group when some groups have no rows at all and must still come back: a left join, a bucket for each key, a conditional count, and a guard on an empty count.

## Key insight

The musicians table decides who appears, so start from it and keep every musician with a left join. Inside each musician's bucket, count the confirmed requests and all requests. A musician with no requests has a total of 0, and dividing by it gives a blank, so show 0 instead.

## Questions that lead there

1. Three musicians and five requests: which requests belong to Mira, and which musician has none? (picture: meet)
2. If we join the two tables the plain way, how many rows come back, and who is missing? (picture: kept-or-lost)
3. What would you want the join to do for a musician with nothing to match, and which table should it start from? (picture: kept-or-lost)
4. We want one row for each musician. How do you turn Mira's three rows into one, and what do you keep from them? (picture: buckets)
5. How would you mark each row as confirmed or not, so the marks can be added up? And what does Sol's single row count as? (picture: buckets)
6. Sol's total is 0. What does the share come out as when you divide by it, and what should it be? (picture: zero-guard)
7. Ivo and Sol both end at 0. What is the difference between them? (picture: zero-guard)
8. Two confirmed out of three: what does the database give when you divide the two counts as they are, and how do you get a decimal rounded to two places? (picture: rounding)
9. Read the final rows aloud. Does every musician appear exactly once? (picture: result)

## Traps

- **Dropping musicians with no requests.** The query joins the plain way, so anyone with no requests is lost. Ask: "What happens to a musician who was never sent a request?" Let them run `no-requests`.
- **A blank where 0 belongs.** The left join keeps the musician, but the share is divided by a total of 0 and comes out blank. Ask: "What should a musician with no requests show?" Let them run `no-requests`.
- **Blanking a zero share.** A confirmed count of zero is turned into a blank, so a real share of 0 disappears. Ask: "A musician whose requests all timed out has a share of what?" Let them run `all-timed-out`.
- **Dividing by the whole table.** The denominator is every request in the table, not the musician's own. Ask: "Which requests belong in Dov's total?" Let them run `all-confirmed`.
- **Whole-number division.** Dividing the two counts as they are cuts every share to a whole number. Ask: "What is one confirmed out of three, written as a decimal?" Let them run `rounding-thirds`.

## Prerequisites

- Grouping rows and counting within each group.
- Matching rows from one table to another by a shared id, and what a join does with a row that has no match.
- Dividing one count by another and rounding the result.
- NULL: a count skips it, and a comparison with it is never true.
