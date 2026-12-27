There are `n` processes, numbered from 0 to `n - 1` by their position in the input. They all arrive at time 0. Process `i` needs `burst[i]` units of CPU time and has priority `priority[i]`.

The CPU runs one process at a time, from start to finish, with no gap between them. A larger priority number means a higher priority, and the highest priority runs first. If two processes have the same priority, the one with the lower position runs first.

<figure data-figure="question"></figure>

- The **waiting time** of a process is the time at which it starts.
- The **turnaround time** of a process is the time at which it finishes: its waiting time plus its burst.

Return two arrays: the waiting time of every process, then the turnaround time of every process. Both are in input order, so index `i` belongs to process `i`.

## Constraints

- `1 <= n <= 10^4`, where `n` is the length of both `burst` and `priority`
- `1 <= burst[i] <= 10^4`
- `1 <= priority[i] <= 10^4`
