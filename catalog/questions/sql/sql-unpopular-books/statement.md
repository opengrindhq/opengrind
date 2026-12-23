A small press wants to find its unpopular titles as of 30 June 2026.

Each row of `press_titles` is one title. `title` is unique, and `first_on` is the date the title first went on sale.

Each row of `copy_sales` is one sale record: `copies` copies of the title `title_id`, sold on the day `sold_on`. Every `title_id` in `copy_sales` is in `press_titles`. A title can have many sale records, several on the same day, or none.

Dates are text such as '2026-02-14'. No column is ever NULL.

List each title that meets both rules:

- It went on sale at least a month ago: its `first_on` is '2026-05-30' or earlier.
- It sold fewer than 10 copies in the last 365 days, from '2025-07-01' to '2026-06-30', both days included. Sales on any other day do not count.

A title with no sales in those 365 days has a total of 0, so it meets the second rule.

## Output

Two columns: `title` and `copies_sold`, the copies the title sold in those 365 days. One row for each listed title, ordered by `copies_sold` ascending, then by `title` ascending.
