A ferry line pays its crews every month. Each row of `ferry_pay_slips` is one pay slip: what one crew member was paid for one month. `slip_id` is unique. `crew_group` is the crew, such as 'deck'. `pay_month` is text, such as '2026-03'. `monthly_pay` is in whole pounds. No column is ever NULL, and two slips may show the same pay.

The **crew average** is the average `monthly_pay` of one crew's slips in one month. The **company average** is the average `monthly_pay` of all slips in that month, each slip counted once, whatever its crew.

For each month and each crew with at least one slip in that month, compare the crew average with the company average of the same month. The verdict is 'above', 'below' or 'same'. Compare the exact averages, without rounding. A crew with no slips in a month gets no row for that month. If the table is empty, return no rows.

## Output

Three columns: `pay_month`, `crew_group` and `verdict`. One row for each month and crew, in ascending order of `pay_month`, then `crew_group`.
