A mountain is `mountain_height` metres tall. A crew of workers flattens it at the same time, and each worker takes one block of metres off the top. Worker `i` needs `worker_times[i]` seconds for the first metre, and the cost of a block grows with each metre added to it.

If worker `i` removes `x` metres in one block, that block takes `worker_times[i] * 1 + worker_times[i] * 2 + ... + worker_times[i] * x` seconds. For example, removing 1 metre takes `worker_times[i]` seconds, and removing 2 metres takes `worker_times[i] + worker_times[i] * 2` seconds.

Every metre must be removed by exactly one worker's block, and a worker may take no metres at all. The crew finishes when the slowest worker finishes.

Return the least number of seconds in which the mountain can be brought down to height 0.

## Constraints

- `1 <= mountain_height <= 10^5`
- `1 <= worker_times.length <= 10^4`
- `1 <= worker_times[i] <= 10^6`
