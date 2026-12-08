## Count the trains at each arrival

The busiest moment at the station is always the arrival of some train, because the count only goes up at arrivals. So for each arrival time `t`, count the trains with arrival at most `t` and departure at least `t`. Keep the largest count. A train that leaves at exactly `t` still counts, since it holds its platform that minute.

This checks every arrival against every train: O(n^2) time, O(1) space. It is correct, just slow for 100,000 trains.

## Sort both lists and sweep

Sort the arrival times and the departure times separately. Walk through both lists in order. An arrival adds one platform and updates the best count. A departure frees one. When an arrival and a departure share a time, take the arrival first, because the train leaving can't hand over its platform in that same minute.

On the first example, `arrival = [1000, 1010, 1020, 1300]` and `departure = [1100, 1030, 1200, 1400]`, the sorted lists give this walk:

| Event | Platforms in use | Best |
|---|---|---|
| 1000 arrives | 1 | 1 |
| 1010 arrives | 2 | 2 |
| 1020 arrives | 3 | 3 |
| 1030 leaves | 2 | 3 |
| 1100 leaves | 1 | 3 |
| 1200 leaves | 0 | 3 |
| 1300 arrives | 1 | 3 |
| 1400 leaves | 0 | 3 |

The answer is 3. Sorting takes O(n log n) time and the sorted copies take O(n) space.
