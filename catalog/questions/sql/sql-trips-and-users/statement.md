A ferry line wants to know how often its crossings are cancelled.

Each row of `people` is one person. `barred` is 1 if the person is barred from the ferry, and 0 if not.

Each row of `crossings` is one booked crossing. `sailed_on` is its day, as text such as '2026-02-05'. `passenger_id` and `skipper_id` are both a `person_id` from `people`, and they can be the same person. `cancelled_by` is 'passenger' or 'skipper' when that side cancelled the crossing, and NULL when it went ahead. No other column is ever NULL.

A crossing counts only when neither its passenger nor its skipper is barred.

For each day from 1 February 2026 to 28 February 2026, both included, find the share of counted crossings that were cancelled, by either side. That is the number cancelled divided by the number counted, rounded to four decimals.

Leave out a day with no counted crossing. A day whose counted crossings all went ahead has a share of 0.

## Output

Two columns, `sailed_on` and `cancelled_share`. One row for each reported day, ordered by `sailed_on` ascending.
