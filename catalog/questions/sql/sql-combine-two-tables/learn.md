## Pattern

Listing rows of one table next to their partners in another, when some rows have no partner. The running example is a choir with singers in one table and addresses in the other: Ada has an address, Bo has none, one address points at a singer who is not there, and one points at nobody.

## Key insight

A join pairs rows that match, and a plain join keeps only the pairs. Bo has no partner, so Bo vanishes without an error. When every singer must stay, name the singers as the side to keep. An unmatched singer then keeps a row, and the address columns come back NULL.

## Questions that lead there

1. Look at the two tables (picture: two-tables). Which singers have an address on file, and which addresses belong to nobody?
2. Rows pair up when `singer_id` is equal (picture: match-rows). Which rows get a line? What about the address with a NULL `singer_id`?
3. Suppose we keep only the pairs (picture: lost-singer). How many rows come back, and who is missing from the choir list?
4. Which table decides the rows of the list: the singers or the addresses (picture: kept)? What should the town column hold for Bo?
5. Run the four joins on the same rows (picture: four-joins). Which one lists only singers, and what do the others add or drop?
6. Could a singer have two address rows? What would the result show then?

## Traps

- **Matching only.** They join the tables and keep only the pairs. Ask: "Does Bo, who has no address, appear in your result?" Let them run `singer-without-address`.
- **Keeping every address.** They start from the addresses and keep each one. Ask: "Whose name goes next to the address that points at a singer who does not exist?" Let them run `orphan-address`.
- **Keeping both sides.** They keep every row from both tables. Ask: "Should a row with no singer appear in a list of singers?" Let them run `mixed-bulk`.
- **Forgetting the singers decide.** They assume every row must survive, so they never ask which table is listed. Ask: "If there are no singers at all, what should come back?" Let them run `no-singers-only-addresses`.

## Prerequisites

- Reading two tables that share a key column.
- Matching rows with a condition after `ON`.
- Knowing that NULL is never equal to anything, not even another NULL.
- A missing partner gives NULL in the other table's columns.
