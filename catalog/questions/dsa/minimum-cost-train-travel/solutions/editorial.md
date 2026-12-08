## Try every route

A trip is a list of tickets that moves forward from station 0 to station N - 1. Any station can be skipped or used, so there are exponentially many trips. Trying them all is correct, but it doesn't scale: O(2^N) time, and O(N) space for the recursion.

## Cheapest cost per station

Let `best[j]` be the cheapest total fare to reach station j. Set `best[0]` to 0. For each later station j, the last ticket of the cheapest trip into j starts at some earlier station i, so `best[j]` is the minimum of `best[i] + price[i][j]` over all i below j.

Tickets only go forward, so every `best[i]` is final before it is used. One pass over the stations, with an inner loop over the earlier ones, fills the whole table: O(N^2) time and O(N) space. The answer is `best[N - 1]`.

Walk through the first example, with 4 stations and fares 4, 9 and 30 from station 0:

| Station | Cheapest way in | Cost so far |
|---|---|---|
| 0 | start | 0 |
| 1 | 0 to 1, fare 4 | 4 |
| 2 | 1 to 2, 4 + 2 = 6 (direct 0 to 2 would be 9) | 6 |
| 3 | 2 to 3, 6 + 6 = 12 (direct 0 to 3 is 30, 1 to 3 is 4 + 25 = 29) | 12 |

The answer is 12. Each station's entry is the best of one ticket from every earlier station, so the table never needs to revisit a station.
