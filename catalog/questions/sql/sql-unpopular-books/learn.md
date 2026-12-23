## Pattern

A total for each row of one table, added up from another table over a range of dates, where a row with nothing to add must still come back with 0. The running example is a press with five titles: Paper Moths, Salt Choir, Blue Ferry, Tin Harvest and Wet Ink.

## Key insight

The titles decide the rows, so start from them and keep every one. A test on a sale only picks which sales attach, so it goes in `ON`. A test on the title itself removes titles, so it goes in `WHERE`. A title with nothing attached has a NULL total, which must become 0 before it is compared with 10.

## Questions that lead there

1. Look at the two tables. Which title has no arrow, and should it be in the answer? (picture: meet)
2. A plain join makes a row for each match. Which title is missing from it, and how would you keep that title? (picture: kept-or-lost)
3. Blue Ferry's only sale was on 2025-06-30. Is that inside the window, and what should Blue Ferry's total be? (picture: where-or-on)
4. If `WHERE` tests the sale date after the join, what happens to Blue Ferry's row, and to Salt Choir's? (picture: where-or-on)
5. What changes when the same test is part of the match in `ON`? (picture: where-or-on)
6. Wet Ink is too new to judge. Do you want to ignore its sales or remove the title, and so where does that test go? (picture: totals)
7. How do Paper Moths' two rows become one, and what does `SUM` give for a title with nothing to add? (picture: totals)
8. Is NULL less than 10? What should the total be before you compare it, and what happens to a total of exactly 10? (picture: cut)
9. Blue Ferry and Salt Choir have the same total. Which comes first, and what in the query decides it? (picture: result)

## Traps

- **Dropping titles that never sold.** The query joins the plain way, so a title with no sale rows is lost. Ask: "What happens to a title that has no sales at all?" Let them run `no-sales`.
- **The sale date tested in WHERE.** The join keeps every title, then `WHERE` removes the ones with no sale inside the window. Ask: "This title's only sale was a day before the window. Is it in your result?" Let them run `only-old-sales`.
- **Comparing NULL with 10.** The total of a title with no sales is left as NULL, so the last filter drops it. Ask: "What does the sum give when there is nothing to add, and is that less than 10?" Let them run `single-row`.
- **Keeping a total of exactly 10.** The last filter uses `<=`. Ask: "Is 10 copies fewer than 10?" Let them run `threshold-ten`.
- **A window that ends a day late.** The range runs to 2026-07-01, so a sale after the reference date is counted. Ask: "Which is the last day whose sales count?" Let them run `window-edge`.
- **Dropping the cutoff day.** The `first_on` test uses `<`, so a title from the cutoff day itself is lost. Ask: "A title went on sale on 2026-05-30. Is that a month ago?" Let them run `new-title-edge`.

## Prerequisites

- Matching rows of two tables on a shared id, and what a join does with a row that has no match.
- Grouping rows and adding up a column within each group.
- The difference between `WHERE`, which filters rows, and `HAVING`, which filters groups.
- NULL: a sum over nothing gives NULL, and a comparison with NULL is never true.
