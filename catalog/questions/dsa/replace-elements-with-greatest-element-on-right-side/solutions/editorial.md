## Scan the right side for each position

For each position, look at every value after it and keep the largest. The last position has nothing after it, so it gets -1. This is correct, and it is easy to check by eye. But each position scans up to the end of the list, so for a list of 10,000 values the scans add up to about 50 million comparisons. The time is O(n²). The result list is O(n) space.

## Walk from the right with a running largest

Every position needs the largest value after it, and that is the largest value after the position beside it, plus the value beside it. So one pass from the right is enough. Keep a running largest, which starts at -1 for the last place. For each position, store the running largest, then raise it with that position's own value, and move left.

Storing before updating matters. The position must get the largest value after it, and it must not see its own value. The loop runs once per position, so the time is O(n).

Walk through `arr = [4, 9, 2, 7]`:

| Position | Value | Stored in result | Running largest after the update |
|---|---|---|---|
| 3 | 7 | -1 | max(-1, 7) = 7 |
| 2 | 2 | 7 | max(7, 2) = 7 |
| 1 | 9 | 7 | max(7, 9) = 9 |
| 0 | 4 | 9 | max(9, 4) = 9 |

The result is `[9, 7, 7, -1]`.
