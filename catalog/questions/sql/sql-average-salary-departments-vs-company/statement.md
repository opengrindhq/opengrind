A ferry line pays its crews every month. Each row of `ferry_pay_slips` is one pay slip: one crew member's pay for one month. `crew_group` is the crew the slip belongs to, such as deck, engine or galley. `pay_month` is text such as '2026-03'. `monthly_pay` is whole pounds. None of the columns is ever NULL. A crew may have no slips in some months, and two slips may have the same amount.

For each pay month, the company average is the average of `monthly_pay` over every slip of that month, each slip counted once, whatever its crew. For each crew that has at least one slip in that month, the crew average is the average of `monthly_pay` over that crew's slips in that month.

For every crew that has slips in a month, say whether its crew average was 'above', 'below' or 'same' as the company average for that month. Compare the exact averages, without rounding. A crew with no slips in a month gets no row for that month. If the table is empty, return no rows.

## Output

Three columns: `pay_month`, `crew_group` and `verdict`, where `verdict` is 'above', 'below' or 'same'. One row for each crew in each month that has slips. The rows are in ascending order of `pay_month`, and then ascending `crew_group`. Each pair of month and crew appears once.
