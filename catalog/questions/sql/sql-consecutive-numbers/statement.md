A ferry company makes a headcount at regular points on its crossings and keeps one row for each one in `ferry_headcounts`. `head_id` numbers the headcounts. A missing number means no headcount was recorded for that slot. `passengers` is the number of people counted, and it is never NULL. Several rows can share the same `passengers` value.

Return each passenger count that appears in at least three rows in a row. Three rows are in a row when their `head_id` values go up by exactly 1 from one row to the next, and all three have the same `passengers` value. A count with a missing number between two of its rows does not count as in a row there. A count can qualify more than once, and it is still returned only once.

## Output

One column, `passengers`, with one row for each qualifying count. Each count appears once. The rows can come in any order.
