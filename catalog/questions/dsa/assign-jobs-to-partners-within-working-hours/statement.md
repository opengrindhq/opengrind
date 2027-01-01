A team of partners takes on customer jobs for one day. Partner `i` works from `start` to `end`, where `partners[i]` is `[start, end]` in whole hours. Partners are numbered from 0.

Each job is also `[start, end]` in whole hours on that day. A partner covers a job when they start at or before the job starts, and finish at or after it ends.

<figure data-figure="question"></figure>

Give every job the lowest-numbered partner who covers it, or -1 if nobody does. Each job is answered on its own, so one partner can be given many jobs, even at the same hour.

Return one answer per job, in the same order as `jobs`.

## Constraints

- `1 <= partners.length <= 10^5`
- `1 <= jobs.length <= 10^5`
- Each partner and each job is `[start, end]` with `0 <= start < end <= 24`
