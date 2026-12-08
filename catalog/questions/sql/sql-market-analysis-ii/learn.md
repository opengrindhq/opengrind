## Pattern

Picking one row per group by its place in an order, then comparing that row with a value the group holds.

## Key insight

Number each seller's sales in date order, with the smaller sale id breaking a same-day tie, keep only the second one, and keep every seller in the result. A seller with no second sale, or with no favorite, answers no.

## Questions that lead there

1. In the example, Ada has three sales. Which one is her second in date order, and what brand is its item?
2. Bo's sales fall on 2 February and 6 February. Which is his second sale, and does its brand match his favorite?
3. Hal has two sales on the same day. What decides which of them comes first?
4. How would you give each of a seller's sales a place, counting from the earliest, so that you can pick out place two?
5. A seller with one sale has no place two. What should that seller get, and how does your result keep that seller at all?
6. If a seller has never sold anything, does your result still show them? What should their answer be?
7. Once you hold one brand per seller, what must be true of the favorite before the answer can be yes?

## Traps

- **Dropping sellers with no second sale.** They join the numbered sales straight to the sellers, so anyone with fewer than two sales disappears. Ask: 'Dee has never sold anything. Does Dee still get a row in your result?' Run `no-sales-seller`.
- **Answering yes for a missing second sale.** They treat an empty brand as a match. Ask: 'Fay made one sale. What is Fay's second sale, and can nothing equal Fay's favorite?' Run `one-sale-seller`.
- **Ordering by date alone.** They ignore the sale id, so same-day sales can swap places. Ask: 'Hal's two sales are on the same day. Would it matter which one counts as first?' Run `same-day-tie`.
- **Matching a missing favorite.** They write the test as 'not equal means no', so a NULL favorite falls through to yes. Ask: 'Jo named no favorite. Can a brand be the same as nothing?' Run `null-favorite`.

## Prerequisites

- Joining two tables on a shared column.
- Sorting rows within a group by more than one column.
- Using a CASE expression to return one of two words.
- Keeping every row of one table when the other table may have no match.
