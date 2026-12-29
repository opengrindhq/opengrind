There are `n` tasks and one processor. Task `i` arrives at time `starts[i]` and needs `durations[i]` units of time to run.

The processor runs the tasks first come, first served:

- Tasks run in order of arrival. If two arrive at the same time, the one listed first in the input runs first.
- It runs one task at a time, and never stops a task once it has begun.
- A task that arrives while the processor is busy waits its turn. If nothing is waiting, the processor sits idle until the next task arrives.

The input is not always in order of arrival.

<figure data-figure="question"></figure>

Return a list where element `i` is the time at which task `i` finishes.

## Constraints

- `1 <= n <= 10^5`
- `starts` and `durations` both have length `n`
- `0 <= starts[i] <= 10^6`
- `1 <= durations[i] <= 10^4`
