A greenhouse logs its temperature, at most once a day. Each row of `greenhouse_readings` is one reading: `reading_id` identifies it, `read_on` is the date, as text such as '2026-02-03', and `degrees` is the temperature in degrees Celsius. No column is ever NULL. Some dates have no reading, and the rows can be stored in any order.

Return each date that was strictly warmer than the calendar day before it. Leave out a date when the day before has no reading, even if an earlier reading was colder.

## Output

One column, `warm_day`, holding the `read_on` of each such date, in ascending order. If no date qualifies, the result is empty.
