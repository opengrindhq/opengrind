A ferry line keeps one row for each crossing it books. In `crossings`, `sailed_on` is the day as text such as '2026-02-05'. `passenger_id` and `skipper_id` each hold a `person_id` from `people`, and every one of them has a row there. `cancelled_by` is NULL when the crossing went ahead. It holds 'passenger' or 'skipper' when the crossing was cancelled by that side.

`people` has one row for each person. `barred` is 1 when the person is barred from the ferry, and 0 when they are not. Neither `barred` nor `sailed_on` is ever NULL.

For each day from 1 February 2026 to 28 February 2026, both ends included, look only at the crossings on that day where the passenger is not barred and the skipper is not barred. Call these the counted crossings. Work out the share of counted crossings that were cancelled by either side: the number cancelled divided by the number counted, rounded to four decimals. A cancellation by either side counts.

Report a day only if it has at least one counted crossing. A day whose crossings are all left out is not reported. Crossings on any other date are ignored.

## Output

Two columns: `sailed_on` and `cancelled_share`. One row for each reported day, in ascending order of `sailed_on`. Each day appears once. The rows must come out in that order.
