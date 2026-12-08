## Scan the whole array for each query

For each query, look at each value in `arr` until one equals it. That is correct, but with `N` values and `Q` queries it is `O(N * Q)` time, about a billion comparisons at the limits, and `O(1)` extra space.

## Binary search for each query

The array is sorted, so one comparison with the middle value tells you which half could still hold the query. If the middle value is smaller than the query, only the right half can hold it. If it is larger, only the left half can. Keep halving the range until it is empty or the middle value matches.

Each query takes at most about 17 steps, since `N` is at most 100,000. So the total is `O(Q log N)` time and `O(1)` extra space.

Walkthrough on example-1, with `arr = [2, 5, 5, 8, 11]`.

Query 11: the range is positions 0 to 4, and the middle position 2 holds 5. That is smaller than 11, so keep positions 3 to 4. The middle position 3 holds 8, also smaller, so keep position 4 alone. Position 4 holds 11, so the answer is 1.

Query 7: the range is positions 0 to 4, and position 2 holds 5. That is smaller than 7, so keep positions 3 to 4. The middle position 3 holds 8, which is larger, so keep positions 3 to 2. That range is empty, so the answer is 0.
