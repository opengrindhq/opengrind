A public library keeps a log of its reading room in `reading_room_log`. Each row is one logged day. `day_no` counts the days since the log started and goes up by one for each day. When a day was never logged, its number is missing from the table altogether. `on_date` is the calendar date. `visitors` is the number of people counted that day. It is NULL when the door counter broke, and a day with a NULL count cannot be judged busy.

A day is busy when it has at least 100 visitors. A stretch of busy days is consecutive when the day numbers go up by exactly one from each busy day to the next. Find every logged day that belongs to a stretch of at least three consecutive busy days. A stretch of one or two busy days does not count.

## Output

Three columns, in this order: `day_no`, `on_date`, `visitors`. Order the rows by `day_no` ascending.
