Each update describes one container. Update `i` says that container `container[i]` had limit `limit[i]` as of time `timestamp[i]`. The updates are not given in any particular order.

Look at one container's updates in time order. Each update after the first is compared with the one just before it: the limit went up if it is larger, went down if it is smaller, and did not change if it is equal.

Return how many containers had at least one increase and at least one decrease.

Updates for the same container have different timestamps.

## Constraints

- `1 <= container.length <= 10^5`
- `container`, `timestamp` and `limit` have the same length
- `0 <= container[i] <= 10^9`
- `0 <= timestamp[i] <= 10^9`
- `0 <= limit[i] <= 10^9`
- Timestamps are distinct among the updates of the same container
