## Pattern

Keeping every title and attaching matching sales from another table, then filtering on a total per title.

## Key insight

Start from the titles, not the sales. Attach each title's sales inside the window, and a title with none still stays, with a total of zero. The date test belongs to the attaching step, so it limits which sales add up, not which titles remain.

## Questions that lead there

1. Take Cold Pier from the no-sales case. Which rows of copy_sales belong to it, and what total would you report for it?
2. If you build the list from the sales log alone, which titles could go missing?
3. A title has three sales, one of them before 2025-07-01. Which of those rows should be added?
4. Where in the query should the date test sit, so that it does not remove titles that have no sales in the window?
5. Once every title has a total, what does the filter compare against, and is a total of exactly 10 kept?
6. How would you order the output so titles with the same total come out by name?

## Traps

- **Dropping quiet titles.** They build the list from matching rows only, so a title with no sales vanishes. Ask: what happens to a title that has no sale rows at all? Run `no-sales`.
- **Date test in the wrong place.** They filter the sales after attaching them, which removes titles whose only sales fall outside the window. Ask: if a title's only sale is dated after the reference date, does it still belong in the answer, and with what total? Harbour Hymns is that case. Run `window-edge`.
- **Strict cut-off.** They keep a total of exactly 10. Ask: is a title with exactly 10 copies unpopular? Run `threshold-ten`.
- **Cut-off day for first sale.** They keep a title first available a day after the cutoff, or drop the cutoff day itself. Ask: which titles were first available exactly one month before the reference date? Run `new-title-edge`.

## Prerequisites

- Joins that keep every row of one table, even when the other table has no match.
- Totalling rows within each group.
- Filtering groups on their total with HAVING.
- Replacing a missing total with zero.
