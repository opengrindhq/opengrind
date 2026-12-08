## Scan forward from each day

For each day, look at the days after it in order. Stop at the first strictly warmer one and record the gap. If the scan reaches the end, record 0.

This is correct and easy to check by hand. On a long run of falling or equal readings, though, every day scans to the end, so the work is O(n²) time. With 100,000 readings that is far too slow.

## Monotonic stack of waiting days

Walk the days left to right with a stack of day numbers that are still waiting. The stack stays in temperature order, with the coldest waiting day on top. When today is warmer than the day on top, that day is settled: pop it and record the gap as today minus its number. Keep popping while the top is colder than today. Then push today.

Take the readings `50, 52, 49, 55, 51`. Day 0 is pushed. Day 1 (52) is warmer than day 0 (50), so day 0 is settled with a gap of 1, and day 1 is pushed. Day 2 (49) is colder, so it is pushed. Day 3 (55) settles day 2 with a gap of 1, then day 1 with a gap of 2, and is pushed. Day 4 (51) is colder than 55, so it is pushed, and days 3 and 4 stay on the stack with 0. The answer is `1, 2, 1, 0, 0`.

Each day is pushed once and popped at most once, so the whole walk is O(n) time and O(n) space.
