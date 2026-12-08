## Try each capacity from the heaviest package up

No capacity below the heaviest package can work, because that package would never fit on a ship. So start there, count the days a capacity needs by loading greedily, and move up one unit at a time until the count fits. This is correct, but the total weight can be 25 million, and each try reads every package. Time is O(n × S) for total weight S, with O(1) extra space.

## Binary search over the capacity

Search between the heaviest package (the low end) and the total weight (the high end). Test the middle capacity by loading greedily: open a new day whenever the next package would push the day over the capacity. If the days needed fit, the answer is at or below the middle, so keep the low half. If not, keep the high half.

Walk through `[5, 1, 4, 2]` with 2 days. The range starts at 5 to 12.

| Low | High | Middle | Days needed | Decision |
|---|---|---|---|---|
| 5 | 12 | 8 | 2 (5 and 1, then 4 and 2) | high = 8 |
| 5 | 8 | 6 | 2 (5 and 1, then 4 and 2) | high = 6 |
| 5 | 6 | 5 | 3 (5, then 1 and 4, then 2) | low = 6 |

The bounds meet at 6, the answer. Each test halves the range, so there are about log₂(S) tests, and each test reads every package. Time is O(n log S), with O(1) extra space.
