There are `n` workers. Worker `i` has a quality `quality[i]` and expects a wage of at least `wage[i]`. You must hire exactly `k` of them as one group, and the group is paid by these rules:

- Every hired worker is paid at least their expected wage.
- Within the group, each worker's pay is proportional to their quality. If one worker has twice the quality of another, that worker is paid twice as much.

Pay can be a fraction; it need not be a whole number. Return the least total amount needed to hire a valid group. Answers within `10^-5` of the true value are accepted.

## Constraints

- `n == quality.length == wage.length`
- `1 <= k <= n <= 10^4`
- `1 <= quality[i], wage[i] <= 10^4`
