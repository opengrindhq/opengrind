A ferry company takes card payments for its crossings. Each row of `ferry_charges` is one attempt to pay. `charged_at` is the time of the attempt, as text such as '2026-01-05 09:12:00'. `card_country` is the country the card was issued in, or NULL when it isn't known. `amount` is in pounds, and `status` is either 'approved' or 'declined'. Only `card_country` can be NULL, and the table can be empty.

For each calendar month and card country, report four numbers: how many attempts were made, how many were approved, the total amount of all the attempts, and the total amount of the approved ones.

Report every month and country pair that has at least one attempt. If none of its attempts was approved, its approved count and approved amount are both 0. Attempts with a NULL country form a group of their own in each month.

Take the month from `charged_at` as it is written, with no change of time zone. Round both amounts to two decimal places.

## Output

Six columns: `month`, `card_country`, `transactions`, `approved_count`, `total_amount`, `approved_amount`. Write the month as 'YYYY-MM', such as '2026-01'. Order the rows by `month`, then by `card_country`, both ascending, with the NULL country first in its month.
