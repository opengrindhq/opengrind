A small press keeps a list of its titles and a log of copy sales.

Each row of `press_titles` is one title. `title` is unique. `first_on` is the date the title first went on sale, as text such as '2025-01-10'. Neither column is ever NULL.

Each row of `copy_sales` is one sale record. `title_id` names the title that was sold, `sold_on` is the day of the sale as text such as '2026-02-14', and `copies` is how many copies that record covers. Neither column is ever NULL. Every `title_id` in `copy_sales` appears in `press_titles`. A title can have many sale records, several on the same day, or none at all.

The reference date is 30 June 2026. The window is the 365 days ending on that date. A sale counts only if its `sold_on` is on or after '2025-07-01' and on or before '2026-06-30'. Sales on any other day do not count.

Leave out a title if its `first_on` is after '2026-05-30'. So a title first available on '2026-05-30' stays in, and a title first available on '2026-05-31' is left out.

For each title that stays in, total the `copies` of its sales inside the window. A title with no sales inside the window has a total of 0, and it still counts.

Keep a title only if its total is strictly less than 10. A total of exactly 10 is not kept.

## Output

Two columns: `title` and `copies_sold`, where `copies_sold` is the total copies inside the window. One row for each kept title, ordered by `copies_sold` ascending, then by `title` ascending. Each title appears once.
