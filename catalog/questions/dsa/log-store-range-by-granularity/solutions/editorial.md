## Split every timestamp into numbers

On each `retrieve`, split both bounds and every stored timestamp at the colons and turn the parts into integers. Keep only as many parts as the granularity needs: one for Year, two for Month, up to six for Second. Comparing two such lists field by field, from the year down, is exactly comparing the times down to that unit. Keep the logs whose list lies between the two bounds' lists, then sort their ids.

It is correct, and with at most `500` calls it is fast enough. It parses every log on every call, though. Time is `O(n + k log k)` per `retrieve` for `n` stored logs and `k` matches, plus the parsing; `put` is `O(1)`. Space is `O(n)`.

## Shorten each timestamp and compare strings

Every field has a fixed width and leading zeros, so text order is time order. Each granularity ends at a fixed position: Year after 4 characters, Month after 7, Day after 10, Hour after 13, Minute after 16 and Second after 19. Cutting a timestamp there drops the finer fields. That is what "compare only down to the granularity" means. Cut `start`, `end` and each stored timestamp to that length. A log matches when its cut string is at least start's and at most end's. Sort the matching ids.

Time is `O(n + k log k)` per `retrieve` and `O(1)` per `put`. Space is `O(n)`.

## Walkthrough

Example 1 stores log 1 at `2009:03:14:08:30:00`, log 2 at `2009:03:15:22:05:41` and log 3 at `2010:01:02:00:00:00`.

| Call | Length | Bounds | Logs cut | Returns |
|---|---|---|---|---|
| Day | 10 | `2009:03:14` to `2009:03:15` | `2009:03:14`, `2009:03:15`, `2010:01:02` | `[1, 2]` |
| Hour | 13 | `2009:03:14:12` to `2009:03:15:00` | `2009:03:14:08`, `2009:03:15:22`, `2010:01:02:00` | `[]` |
| Year | 4 | `2009` to `2010` | `2009`, `2009`, `2010` | `[1, 2, 3]` |

At Day, logs 1 and 2 sit inside and log 3 is after the end. At Hour, log 1 is before the start hour, and logs 2 and 3 are after the end hour. At Year, all three are in.

## Going further

With many more calls, keep the logs sorted by timestamp. Binary search then finds the first log at or after `start`'s cut string and the last one whose cut string is at most `end`'s. A `retrieve` then costs `O(log n + k log k)`.
