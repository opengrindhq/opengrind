There are n processes, numbered from 0 to n - 1 by their position in the input. All of them arrive at time 0. Process i needs `burst[i]` units of CPU time and has priority `priority[i]`.

Run the processes one at a time, without stopping. A larger priority number means a higher priority. The process with the highest priority runs first, then the next highest, and so on. If two processes have the same priority, the one with the lower position runs first.

For each process, the waiting time is how long it waits before it starts. Its turnaround time is the time from 0 until it finishes, which is its waiting time plus its burst.

Return two arrays. The first holds the waiting time of each process, and the second holds the turnaround time of each process, both in the original order of positions.

## Constraints

- `1 <= n <= 10^4`, where n is the length of both `burst` and `priority`
- `1 <= burst[i] <= 10^4`
- `1 <= priority[i] <= 10^4`
