A library logs its reading room in `reading_room_log`, one row for each logged day. `day_no` numbers the days in order, `on_date` is the date, and `visitors` is how many people were counted that day.

- If a day was never logged, it has no row, so its `day_no` is missing.
- `visitors` is NULL when the door counter broke.

A day is busy when it has at least 100 visitors. A day with a NULL count is not busy. Busy days are consecutive when each one's `day_no` is exactly one more than the one before.

Return every day that belongs to a stretch of three or more consecutive busy days.

## Output

Three columns, in this order: `day_no`, `on_date`, `visitors`. Order the rows by `day_no` ascending.
