A company has `n` employees, numbered `0` to `n - 1`. News starts with the head, employee `head_id`, at minute 0.

Every other employee reports to exactly one direct manager. `manager[i]` is the direct manager of employee `i`, and `manager[head_id]` is `-1`. Following managers up from any employee leads to the head.

Once employee `i` has the news, they take `inform_time[i]` minutes to pass it on. At the end of that time, all their direct reports hear it together. Each report then starts to pass it on in the same way, without waiting for anyone else.

<figure data-figure="question"></figure>

Return the minute at which the last employee hears the news.

## Constraints

- `1 <= n <= 10^5`
- `0 <= head_id < n`
- `manager.length == n` and `inform_time.length == n`
- `0 <= manager[i] < n` for every employee except the head
- `0 <= inform_time[i] <= 1000`
- `inform_time[i] == 0` when employee `i` has no direct reports
