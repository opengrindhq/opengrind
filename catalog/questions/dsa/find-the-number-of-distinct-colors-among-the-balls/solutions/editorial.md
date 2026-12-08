## Recount after every query

Keep the color of every painted ball. After each query, look at all the painted balls and count the distinct colors. The answer after each query is correct, because it is counted from the balls as they are right now.

The cost is the problem. Each query scans up to n balls, so the total is O(n²) time, with O(n) space. At 10^5 queries that is far too many steps.

## Track how many balls wear each color

Keep two maps. The first gives the color each ball wears now. The second gives how many balls wear each color. A query on ball `b` with color `c` first looks up the old color of `b`, if it has one, and takes one ball off that count. If that count falls to zero, the color is gone and is removed from the map. Then `b` is put on color `c`, and that count goes up by one. The answer is the number of entries in the second map.

Each query touches at most two entries, so it takes constant time. The whole run is O(n) time and O(n) space.

On the first example, `limit = 3` and `queries = [[0, 2], [2, 2], [0, 3], [1, 2]]`:

| Query | Ball's old color | Counts after | Answer |
|---|---|---|---|
| `[0, 2]` | none | `{2: 1}` | 1 |
| `[2, 2]` | none | `{2: 2}` | 1 |
| `[0, 3]` | 2, count goes to 1 | `{2: 1, 3: 1}` | 2 |
| `[1, 2]` | none | `{2: 2, 3: 1}` | 2 |

The answers are `[1, 1, 2, 2]`.
