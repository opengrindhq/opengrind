A restaurant keeps one row for each bill it takes. Each row of `bistro_bills` is one bill. `served_on` is the day the bill was served, as text such as '2026-03-07', and `amount_paid` is what the guest paid for that bill. Neither column is ever NULL. A day can have several bills, and a day can have none.

For each day, look at the seven calendar days that end on that day: the day itself and the six days before it. Add up every bill served on those seven days. A calendar day with no bills counts as 0 in that total: it adds nothing, but it still takes one of the seven places.

Report a day only if it has at least one bill and the seven days ending on it all come on or after the first day that has any bill. In other words, the day must be at least six calendar days after the earliest `served_on` in the table. A day with no bills is never reported itself, even though it counts as 0 inside the seven-day runs of later days. If the table covers fewer than seven calendar days, nothing is reported. An empty table reports nothing either.

For each reported day, give the seven-day total, rounded to two decimals. Also give the seven-day average: the unrounded total divided by 7, rounded to two decimals.

## Output

Three columns: `served_day`, `seven_day_total`, `seven_day_average`. One row for each reported day, in ascending order of `served_day`. Each day appears once.
