A studio sells class bookings. Each row of `studio_bookings` is one booking: `member_ref` is the member who made it, `booked_on` is the day it was made, as text such as '2026-03-02', and `fee_paid` is the fee in pounds. A member can book many times. No column is ever NULL, and the table can be empty.

A booking qualifies if its `fee_paid` is more than 15.00. A fee of exactly 15.00 does not qualify.

For each calendar month, count the qualifying bookings and the different members who made them. A member with several qualifying bookings in a month counts once in that month.

Report every month that has at least one booking, even if none of them qualifies. Such a month shows 0 in both counts. A month with no bookings at all is not reported.

## Output

Three columns: `month`, `qualifying_bookings`, `distinct_members`. One row for each reported month, in ascending order of `month`. Write the month as 'YYYY-MM', such as '2026-03'.
