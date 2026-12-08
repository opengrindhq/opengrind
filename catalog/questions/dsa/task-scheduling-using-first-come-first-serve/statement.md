There are `n` tasks. Task `i` arrives at time `starts[i]` and needs `durations[i]` units of processing.

A single processor works through them first come first serve. Tasks are taken in order of arrival time. When two tasks arrive at the same time, the one listed first in the input goes first. The processor runs one task at a time and never stops a task once it has begun. If the processor is idle when a task arrives, it starts that task straight away. Otherwise the task waits until the processor is done with the task before it.

Return a list where element `i` is the time at which task `i` finishes.

## Constraints

- `1 <= n <= 10^5`
- `0 <= starts[i] <= 10^6`
- `1 <= durations[i] <= 10^4`
