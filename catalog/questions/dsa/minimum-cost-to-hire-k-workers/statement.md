There are `n` workers. Worker `i` has a quality `quality[i]` and expects a wage of at least `wage[i]`. Hire exactly `k` of them as one group, paid by these rules:

- Every hired worker is paid at least their expected wage.
- Pay within the group is proportional to quality. A worker with twice the quality of another is paid twice as much.

Return the least total pay for a valid group. Pay can be a fraction, and an answer within `10^-5` of the true value is accepted.

<figure data-figure="question"></figure>

Two workers may have the same quality or the same wage.

## Constraints

- `n == quality.length == wage.length`
- `1 <= k <= n <= 10^4`
- `1 <= quality[i], wage[i] <= 10^4`
- All qualities and wages are integers.
