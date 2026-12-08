## Pattern

Working out a share for each group when some groups have no rows at all, and those groups must still come back.

## Key insight

The result needs one row for every musician, even one with no requests. Start from the musicians, so nobody is lost. Then count each musician's requests. When the count is zero, the share is zero.

## Questions that lead there

1. In the example, how many requests does Mira have, and how many were confirmed? What share does that give?
2. Tobi has one request that timed out. Should it be in the total, and why?
3. Imagine Tobi had no requests at all. Would your query still return a row for Tobi?
4. In the no-requests dataset, what should Sol's row show? What does dividing by a count of zero give you?
5. Dov's requests were all confirmed. What should his share be, and what did you divide by?
6. A musician whose requests all timed out has no confirmations. What should the share be?
7. Which table decides which musicians appear in the result, and which table only supplies the counts?

## Traps

- **Dropping musicians with no requests.** The query starts from the requests and loses anyone with none. Ask: "What happens to a musician who was never sent a request?" Let them run `no-requests`.
- **Blanking a zero share.** The confirmed count is zero, so the share comes out blank. Ask: "A musician whose requests all timed out has a share of what?" Let them run `all-timed-out`.
- **Dividing by the whole table.** The denominator is every request in the table, not the musician's own. Ask: "Which requests belong in Dov's denominator?" Let them run `all-confirmed`.

## Prerequisites

- Grouping rows and counting within each group.
- Matching rows from one table to another by a shared id.
- Dividing one count by another and rounding the result.
- Reading a table where a group may have no rows.
