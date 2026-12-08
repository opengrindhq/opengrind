## Pattern

Finding the group with the largest count, where every tied group must come back.

## Key insight

Count each buyer first. Then keep every buyer whose count equals the largest count. Taking just one row would drop the other tied buyers.

## Questions that lead there

1. In the example, how many pickups does each buyer have? Who is on top?
2. Change the example so that Ben has one more pickup. Who should the answer list now, and how many buyers are there?
3. Suppose you sort the buyers by their count and keep only the first line. What happens when two buyers share the top count?
4. How could you write the largest count as one number, and compare each buyer's count with it?
5. In a table with one pickup, what should come back? Does your method still return that buyer?
6. Does a buyer with fewer pickups than the top ever belong in the answer?
7. If you counted distinct days instead of pickups, could the top buyer change? Try it on the same-day-pickups table.

## Traps

- **Keeping only one row.** They sort by count and take the first line. Ask: what if two buyers share the top count? Let them run `tie-for-first`.
- **Dropping a third tie.** They handle a pair but not three buyers at the top. Ask: how many buyers should come back when three share the top? Let them run `three-way-tie`.
- **Dropping a single pickup.** They keep only buyers with more than one pickup. Ask: what should come back when there is only one pickup? Let them run `single-pickup`.
- **Counting days, not pickups.** They count distinct dates. Ask: does Eli's three pickups on one day count as one or three? Let them run `same-day-pickups`.

## Prerequisites

- Counting rows per group with GROUP BY.
- Comparing a value with a single summary number.
- The difference between counting rows and counting distinct values.
- Reading a result that may hold several rows.
