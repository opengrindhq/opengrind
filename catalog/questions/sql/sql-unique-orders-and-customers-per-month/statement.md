A studio sells class bookings. Each row of `studio_bookings` is one booking. `booked_on` is the day the booking was made, as text such as '2026-03-02'. `member_ref` is the member who made the booking, and the same member can book many times. `fee_paid` is the fee for that booking in pounds. Neither `member_ref`, `booked_on` nor `fee_paid` is ever NULL. The table can be empty.

For each calendar month, count the bookings whose `fee_paid` is more than 15.00. A fee of exactly 15.00 does not count, and neither does anything below it. Also count how many different members made those qualifying bookings. A member who booked twice in the same month counts once in that month.

Report every month that has at least one booking of any kind, even if none of its bookings qualifies. Such a month shows 0 in both counts. A month with no bookings at all is not reported.

The month is the first seven characters of `booked_on`, written as 'YYYY-MM'. No rounding applies, since every count is a whole number.

## Output

Three columns: `month`, `qualifying_bookings`, `distinct_members`. One row for each reported month, in ascending order of `month`. Each month appears once.
