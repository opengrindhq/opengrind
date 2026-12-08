A team has `n` members, numbered from `0` to `n - 1`.

`logs` is a list of entries in time order. The entry `[member, finish]` says that the next job was handled by that member and ended at time `finish`. The first job begins at time 0. Each job begins as soon as the job before it has ended, so a job's length is its finish time minus the finish time of the job before it.

Return the member who handled the longest job. If several jobs share the longest length, return the smallest member number among the members who handled them.

## Constraints

- `2 <= n <= 500`
- `1 <= logs.length <= 500`
- Each entry in `logs` has exactly two numbers.
- `0 <= member <= n - 1`
- `1 <= finish <= 500`
- Two entries in a row never name the same member.
- The finish times strictly increase from one entry to the next.
