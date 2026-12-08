A bakery keeps one row for each sale in `bakery_sales`. `buyer` is the name of the customer who bought, as text. Two rows with the same `buyer` text are the same customer. `sold_on` is the day of the sale as text in the form 'YYYY-MM-DD'. Neither column is ever NULL. A customer can make many sales, and a customer can have none in a given half of the year.

The first half of 2026 runs from 1 January 2026 to 30 June 2026, both days included. The second half runs from 1 July 2026 to 31 December 2026, both days included. Sales dated in any other year are ignored.

Return the `buyer` of every customer who bought at least once in the first half of 2026 and never bought in the second half of 2026. Each customer appears once.

## Output

One column, `buyer`, with one row for each lapsed customer. The rows can come in any order.
