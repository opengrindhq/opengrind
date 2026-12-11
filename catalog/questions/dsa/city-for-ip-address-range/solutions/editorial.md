## Check every range

First turn each address into one number. Read the four parts left to right and keep `value = value * 256 + part`. The result keeps the address order: `9.255.255.255` becomes `167772159` and `10.0.0.0` comes right after it. As text, `"9..."` would sort after `"10..."`, which is wrong.

Now go through the rows. A range holds `ip` when `start <= ip <= end` as numbers, with both ends included. Return the first city that matches, or an empty string. Ranges never overlap, so at most one row can match.

This takes `O(n)` time and `O(1)` extra space. For one query it is already fast enough.

## Sort by start, then search

When one table answers many queries, scanning every row each time adds up. Convert and sort the rows by start once, in `O(n log n)` time and `O(n)` space. Then each query takes `O(log n)`.

Because ranges never overlap, the only range that can hold `ip` is the last one that starts at or before it. Every earlier range ends before that one starts, so it ends before `ip` too. Binary search finds that last start. Then check its end: if `ip` is past it, `ip` sits in a gap and the answer is an empty string. Use 64-bit integers in Java and C++, since `255.255.255.255` is `4294967295`, past the 32-bit signed limit.

Example 1, with query `10.0.2.200`, which is `167772872`. Sorted by start:

| Index | Range | Start | End | City |
|---|---|---|---|---|
| 0 | 10.0.1.0 to 10.0.1.255 | 167772416 | 167772671 | Hillview |
| 1 | 10.0.2.0 to 10.0.2.255 | 167772672 | 167772927 | Riverton |
| 2 | 10.0.3.0 to 10.0.3.255 | 167772928 | 167773183 | Lakeside |

- `low = 0`, `high = 2`, `mid = 1`. The start `167772672` is not above the query, so remember index 1 and set `low = 2`.
- `mid = 2`. The start `167772928` is above the query, so set `high = 1`. The search stops.
- Index 1's end `167772927` is not below the query, so the answer is `Riverton`.
