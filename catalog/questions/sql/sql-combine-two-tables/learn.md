## Pattern

Listing rows from one table next to matching rows from another, when some rows have no match on the other side.

## Key insight

A plain match keeps only the pairs that agree. When a singer has no address, the pair vanishes. If every singer must stay, name the singers as the side to keep. The address columns then come back blank when nothing matches.

## Questions that lead there

1. In the example, how many singers and how many address rows are there? Must those two counts always match?
2. Suppose Bo had no address row at all. Would Bo still appear in your result? Why or why not?
3. Which table decides which rows are kept: the singers or the addresses?
4. Look at an address row whose singer_id matches no singer. Should it appear in a list of singers?
5. If you keep every singer, what goes in the town column for a singer with no address?
6. Could a singer have two address rows? What would your result show then?
7. How would you check that each singer appears exactly once in the result?

## Traps

- **Matching only.** They join the two tables and keep only the matched pairs. Ask: "Does Bo, who has no address, appear in your result?" Let them run `singer-without-address`.
- **Keeping every address.** They start from the addresses and keep each one. Ask: "Whose name goes next to the address that is linked to nobody?" Let them run `orphan-address`.
- **Keeping both sides.** They keep every row from both tables. Ask: "Should a row with no singer appear in a list of singers?" Let them run `mixed-bulk`.
- **Forgetting the singers decide.** They assume every row must survive, so they never ask which table is listed. Ask: "If there are no singers at all, what should come back?" Let them run `no-singers-only-addresses`.

## Prerequisites

- Reading two tables that share a key column.
- Matching rows with a condition in the join.
- Knowing that a missing match gives blanks in the other table's columns.
- Filtering rows with a condition.
