A bakery keeps one row for each sale in `bakery_sales`. `buyer` is the customer's name, and rows with the same name are the same customer. A customer can have many sales. `sold_on` is the day of the sale, as text in the form 'YYYY-MM-DD'. Neither column is ever NULL.

A **lapsed** customer bought at least once in the first half of 2026 and never in the second half of 2026.

- The first half is 1 January to 30 June 2026, both days included.
- The second half is 1 July to 31 December 2026, both days included.
- Sales in any other year are ignored.

Return the name of every lapsed customer, once each.

## Output

One column, `buyer`. The rows can come in any order.
