You get a list of positive integers `arr`. A run is one or more numbers that sit next to each other in the list. Count the runs whose total is odd.

Runs at different positions count separately, even when they hold the same numbers. If no run has an odd total, return 0.

<figure data-figure="question"></figure>

The count can be very large, so return it modulo 1000000007.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 100`
