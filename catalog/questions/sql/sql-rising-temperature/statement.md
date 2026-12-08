A greenhouse records one temperature reading for each day it was checked. Each row of `greenhouse_readings` is one reading. `read_on` is the date as text, such as '2026-02-03', and `degrees` is the temperature that day in degrees Celsius. Neither column is ever NULL. Each date appears at most once, but some dates have no reading at all, and rows may be stored in any order.

Return each date whose temperature was strictly higher than the temperature on the calendar day one day before it. The day before is found by its date, not by its place in the table. If the day before has no reading, the date is not reported. A date whose temperature equals the day before's temperature is not reported either. If the table is empty, or no date qualifies, the result is empty.

## Output

One column, `warm_day`, holding the `read_on` date of each reported day. One row for each reported day, in ascending order of `warm_day`.
