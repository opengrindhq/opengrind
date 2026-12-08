## Count the car at every kilometre

The road has at most 1,000 kilometres, so the simplest check is to visit each kilometre and add up the passengers whose trip covers it. A passenger is on board from their pickup kilometre up to, but not including, their drop-off kilometre. If any kilometre has more people than seats, the answer is `false`.

That is O(L × n) time, where L is the road length and n the number of trips, and O(1) extra space. At the limits that is about a million steps, so it is fast enough here.

## Record the changes and run a total

The load only changes at pickup and drop-off kilometres. Store the passengers boarding at each kilometre as a positive change, and the passengers leaving as a negative one. Then walk the road once from west to east, keeping a running total. That total is the load at each kilometre, and a drop-off there has already been subtracted before the check.

On the first example, `trips = [[4, 0, 3], [2, 1, 4], [3, 3, 6]]` and `capacity = 6`:

| Kilometre | Changes there | Running load |
|---|---|---|
| 0 | +4 | 4 |
| 1 | +2 | 6 |
| 2 | none | 6 |
| 3 | −4 and +3 | 5 |
| 4 | −2 | 3 |
| 5 | none | 3 |
| 6 | −3 | 0 |

The largest load is 6, which is not more than 6, so the answer is `true`.

This takes O(n + L) time and O(L) space: one pass over the trips and one over the road.
