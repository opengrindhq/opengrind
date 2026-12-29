A company has `n` buildings, labelled `0` to `n - 1`. Some employees have asked to move to another building.

Each entry `requests[i] = [from, to]` is one employee who wants to leave building `from` and enter building `to`. The same entry can appear more than once: each copy is a different employee. When `from` and `to` are the same, the employee asks to stay in their building.

You choose which requests to grant. Every building is full, so each one must end with as many employees as it started with. That means that, for every building, the number of granted requests leaving it equals the number entering it.

Return the largest number of requests you can grant together. A granted request to stay counts as one. If no request can be granted, return 0.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 20`
- `1 <= requests.length <= 16`
- `requests[i].length == 2`
- `0 <= requests[i][0] < n` and `0 <= requests[i][1] < n`
