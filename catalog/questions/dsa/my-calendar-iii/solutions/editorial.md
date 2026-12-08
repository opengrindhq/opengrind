## Count the bookings at every start time

Keep every booking. After each new one, take each booking's start time and count how many bookings cover that moment. The biggest count is the answer.

This is correct, because the busiest moment always begins at some booking's start: nothing gets busier between two starts. But every call scans the whole calendar at each start. With n bookings that is O(n^2) per call, and O(n^3) over 400 calls.

## Sweep the starts and ends in time order

Each booking adds a +1 at its start and a -1 at its end. Put all the changes in one list sorted by time. At a tie, put the -1 first, so a booking that ends at 5 is gone before one that starts at 5 is counted. Walk the list with a running total; the largest total is the answer.

Keep the list between calls, add the two new changes, and sort. That is O(n log n) per call and O(n) space.

Walk through the first example, with bookings 1 to 4, 2 to 6, 3 to 5 and 7 to 9:

| Call | Changes after sorting | Largest running total |
|---|---|---|
| book(1, 4) | (1,+1) (4,-1) | 1 |
| book(2, 6) | (1,+1) (2,+1) (4,-1) (6,-1) | 2 |
| book(3, 5) | (1,+1) (2,+1) (3,+1) (4,-1) (5,-1) (6,-1) | 3 |
| book(7, 9) | the same, plus (7,+1) (9,-1) | 3 |

The running total reaches 3 at time 3, and the later bookings never push it higher.
