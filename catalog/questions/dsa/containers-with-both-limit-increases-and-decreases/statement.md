You are given a list of limit updates for some containers. Update `i` says that container `container[i]` had limit `limit[i]` from time `timestamp[i]`. The updates are in no particular order.

Take one container's updates in time order. Compare each one after the first with the one just before it:

- a larger limit is an **increase**
- a smaller limit is a **decrease**
- an equal limit is no change

Return how many containers had at least one increase and at least one decrease.

The picture shows the last example, one column for each update.

<figure data-figure="question"></figure>

## Constraints

- `1 <= container.length <= 10^5`
- `container`, `timestamp` and `limit` have the same length
- `0 <= container[i] <= 10^9`
- `0 <= timestamp[i] <= 10^9`
- `0 <= limit[i] <= 10^9`
- Timestamps are distinct among the updates of the same container
