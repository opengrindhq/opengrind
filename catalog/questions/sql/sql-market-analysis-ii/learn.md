## Pattern

Pick one row of each group by its place in an order, then compare it with a value the group holds, without losing the groups that have no such row.

## Key insight

"Second" is a place in one seller's own sales. Give each sale a number in its seller's list, by date and then by sale_id, so the second sale is always the same one. Then start from the sellers and join the number twos to them. A seller with no second sale, or no favorite, has a NULL in the comparison. Testing with = then gives NULL, which is not true, so the answer is no.

## Questions that lead there

1. Look at the three tables. Which seller has only one sale, and which has none? (picture: tables)
2. The question is about brands. Which table holds the brand of a sale, and how do you reach it? (picture: find-brand)
3. What would give each seller a list of their own, earliest sale first, without losing a row? (picture: lists)
4. Nora's sales 13 and 14 share a day. Can the date alone say which one is second? (picture: lists)
5. What if you count by sale_id alone? Where does sale 18 land? (picture: same-day)
6. The question says the smaller sale_id comes first on a shared day. What can you sort by so that sale 13 is second every time? (picture: same-day)
7. Why can the filter on the number not sit in the query that computes it? Which sellers have no row after the filter? (picture: second)
8. Every seller needs an answer. What does a plain join do to Pia and Sam, and what keeps them? (picture: keep)
9. Raj has a second sale but no favorite. What does comparing a brand with NULL give, and which answer should that become? (picture: compare)
10. If you test "different means no, else yes", who gets a wrong yes? What if you compare with IS? (picture: other-tests)
11. Without numbering: how could a small query for one seller skip the first sale and take the next? (picture: skip)

## Traps

- **Dropping sellers with no second sale.** The candidate uses a plain join to the numbered sales, so anyone with fewer than two sales disappears. Ask: "Dee has never sold anything. Does Dee still get a row?" Let them run `no-sales-seller`.
- **Yes for a missing second sale.** The candidate treats a missing brand as a match. Ask: "Fay made one sale. What is Fay's second sale, and can nothing equal Fay's favorite?" Let them run `one-sale-seller`.
- **Sorting by the date alone.** The candidate leaves out sale_id, so two sales on one day can swap places. Ask: "Hal's two sales are on the same day. Which one counts as first?" Let them run `same-day-tie`.
- **Testing for different instead of equal.** The candidate writes "no when the brands differ, else yes", so a NULL falls through to yes. Ask: "Jo named no favorite. What does the comparison give, and where does it land?" Let them run `null-favorite`.
- **Matching two missing values.** The candidate compares with IS to handle NULL, so a seller with no favorite and no second sale gets yes. Ask: "Sam has no favorite and no sales. Are those two the same?" Let them run `five-sellers`.

## Prerequisites

- Joining two tables on a shared column, and what a left join keeps.
- Sorting by more than one column.
- Dates as text in year-month-day form sort in date order.
- What a comparison with NULL gives, and how CASE picks a branch.
- What a window function is, at least in outline.
