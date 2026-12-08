A ferry company takes card payments for its crossings. Each row of `ferry_charges` is one payment attempt. `charged_at` is the time of the attempt, as text in the form 'YYYY-MM-DD HH:MM:SS'. The time is recorded as it is, with no change of time zone. `card_country` is the country the card was issued in, or NULL when the company does not know it. A NULL country is a country of its own, and it is reported as its own group. `status` is either 'approved' or 'declined'. `amount` is the price of the attempt in pounds and is never NULL.

For each calendar month and each card country, report the number of payment attempts, the number of approved attempts, the total amount of all attempts, and the total amount of the approved attempts. The month is the calendar month of `charged_at`. A payment at 23:59:59 on the last day of a month belongs to that month, and a payment at 00:00:00 on the first day of the next month belongs to the next month.

Report one row for each combination of month and card country that has at least one payment attempt. The two amount columns are rounded to two decimals. A month and country with no approved attempts has an approved count of 0 and an approved amount of 0.

## Output

Six columns: `month`, `card_country`, `transactions`, `approved_count`, `total_amount`, `approved_amount`. `month` is text in the form 'YYYY-MM'. `card_country` is NULL for the unknown countries. Order the rows by `month` ascending, then by `card_country` ascending, with a NULL country first within its month. Each month and country pair appears once.
