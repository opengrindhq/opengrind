## Try every total time

Sort the courses by last day, then add them one at a time. Keep a table where `best[t]` is the most courses that take exactly `t` days in total, with every last day met. A course of duration `d` and last day `l` can extend any entry `best[t - d]` into `best[t]`, as long as `t` is at most `l`. The answer is the largest entry in the table.

This is correct, because courses are placed in last-day order and each one is checked as it goes in. It takes O(n × T) time, where T is the largest last day, so about 10^8 steps at the limits. Space is O(T).

## Drop the longest course when late

Sort by last day, and keep the courses taken so far in a max-heap of durations along with their running total. Take the next course. If the total is now past its last day, something has to go, and the longest course taken so far is the best choice. It may be the course just added. Removing the longest one frees the most time.

Each course is pushed and popped at most once, so the time is O(n log n) and the space is O(n).

On the first example, `[[4, 6], [2, 3], [3, 10], [5, 12]]`, sorted by last day:

| Course (duration, last day) | Total | Within last day? | Taken (durations) |
|---|---|---|---|
| 2, 3 | 2 | yes | 2 |
| 4, 6 | 6 | yes | 4, 2 |
| 3, 10 | 9 | yes | 4, 3, 2 |
| 5, 12 | 14, then 9 after dropping the 5 | no, so drop the longest | 4, 3, 2 |

Three courses are left, so the answer is 3.
