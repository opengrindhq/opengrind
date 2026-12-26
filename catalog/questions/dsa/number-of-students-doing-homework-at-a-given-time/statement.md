Each student in a class did homework in one session. Student `i` started at minute `start_time[i]` and finished at minute `end_time[i]`. They worked the whole time without a break, and both the start minute and the finish minute are part of the session.

You are also given a minute, `query_time`. Return how many students were working at that minute. If nobody was, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `start_time.length == end_time.length`
- `1 <= start_time.length <= 100`
- `1 <= start_time[i] <= end_time[i] <= 1000`
- `1 <= query_time <= 1000`
