## Pattern

Finding rows that point at a row of the same table which is no longer there. The running example is a bakery with four bakers. Gil's lead is Hana, who is still here and well paid. Hana's and Jun's lead has left. Kit has no lead at all.

## Key insight

To show that a lead has left, look for their row in the whole table and check that nothing was found. A baker with no lead also finds nothing, because NULL equals no id. So that baker needs a test of their own.

## Questions that lead there

1. Look at the four bakers (picture: by-hand). Which of them should come back, and what keeps each of the others out?
2. Start with the pay (picture: pay-line). Who goes, and what should happen to a baker paid exactly 30000?
3. Take one baker at a time and look for their lead's row (picture: find-lead). Which table do you search? What do Jun and Kit each find?
4. Jun and Kit both find nothing (picture: all-tests). What is different about them, and which test tells them apart?
5. Keep every low-paid baker and put their lead's row beside them (picture: left-rows). What are the two reasons for a blank there?
6. Suppose you search only the low-paid rows for the lead (picture: short-search). What happens to Gil, and why?
7. Now put all the `baker_id` values in one list and ask whether the lead is missing from it (picture: two-lists). What changes if the list is made of `lead_baker_id` instead?

## Traps

- **Keeping a baker with no lead.** They keep everyone whose lead was not found. Ask: "This baker's lead is NULL. Did somebody leave, or was there never a lead?" Let them run `head-baker-no-lead`.
- **Letting in pay on the limit.** They write at most 30000. Ask: "Is 30000 under 30000?" Let them run `exactly-30000`.
- **Searching only the low-paid rows.** They cut the table down by pay first, then look for the lead in what is left. Ask: "The lead earns 36000. Is their row among the ones you search?" Let them run `well-paid-lead`.
- **Testing against the list of leads.** They check that the baker's own id is not among the `lead_baker_id` values. Ask: "One item in that list is NULL. Can SQL say that an id differs from it?" Let them run `dangling-in-id-order`.

## Prerequisites

- Filtering rows with `WHERE` and a numeric limit.
- Using one table twice in a query, under two short names.
- Knowing that a comparison with NULL gives NULL, and that `WHERE` keeps a row only when its test is true.
- Reading a query that sits inside another query's `WHERE`.
