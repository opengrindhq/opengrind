Each partner works one day, from `start` to `end` in whole hours, where `partners[i]` is `[start, end]`.

Each customer job is also a slot `[start, end]` on that day, in whole hours.

Give every job the lowest-numbered partner whose working hours cover the whole job. A partner covers a job when the partner starts at or before the job starts, and finishes at or after the job ends. If no partner covers the job, give it -1.

Return one answer per job, in the same order as `jobs`.

## Constraints

- `1 <= partners.length <= 10^5`
- `1 <= jobs.length <= 10^5`
- Each partner and each job is `[start, end]` with `0 <= start < end <= 24`
