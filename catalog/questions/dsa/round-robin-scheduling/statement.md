There are `n` processes, numbered from 1 to `n`. Process `i` arrives at time `arrival[i - 1]` and needs `burst[i - 1]` units of CPU time in total.

The CPU runs processes in slices. When it picks a process, that process runs for at most `quantum` units. If it still needs CPU time, it waits to be picked again. Time starts at 0. A process can be picked only after it has arrived. The CPU sits idle only when no process is waiting.

When events happen at the same moment, these rules apply:
- Processes that arrive at the same time join the wait in order of lower number first.
- A new arrival joins the wait before a process that has just finished a slice and still needs time.
- Otherwise, processes are picked in the order they started waiting.

Return a list where entry `i` is the time at which process `i + 1` finishes all of its CPU time.

## Constraints

- `1 <= n <= 1000`
- `0 <= arrival[i] <= 10^6`
- `1 <= burst[i] <= 1000`
- `1 <= quantum <= 1000`
