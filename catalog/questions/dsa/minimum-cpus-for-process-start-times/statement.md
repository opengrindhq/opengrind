You have `n` processes and some identical CPUs. Process `i` is ready at time `starts[i]`, and each process needs one CPU for `duration` units of time.

- A process can't start before its ready time. It may start later.
- Once it starts, it runs without a break.
- A CPU runs one process at a time. It can start the next one the moment the last one ends.
- Time starts at 0, and every CPU is free then.

No matter how many CPUs you have, the process that is ready last can't end before its ready time plus `duration`. With enough CPUs nobody waits, and everything is done by then. So the earliest possible finish is `max(starts) + duration`.

Return the fewest CPUs that let every process finish by that time.

The ready times come in any order, and several processes can be ready at the same time.

<figure data-figure="question"></figure>

## Constraints

- `1 <= starts.length <= 10^5`
- `0 <= starts[i] <= 10^9`
- `1 <= duration <= 10^9`
