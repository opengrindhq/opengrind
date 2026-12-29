A mountain is `mountain_height` metres tall. A crew of workers brings it down to 0. They all start at the same time and work side by side.

Each metre a worker removes takes longer than its last. Worker `i` needs `worker_times[i]` seconds for its first metre, twice that for its second, three times that for its third, and so on. So removing `x` metres takes it `worker_times[i] × (1 + 2 + ... + x)` seconds. With a worker time of 3, three metres take 3 + 6 + 9 = 18 seconds.

Each metre is removed by one worker, and a worker may remove none.

Share out the metres so that the last worker to finish is done as early as possible. Return that time in seconds.

<figure data-figure="question"></figure>

## Constraints

- `1 <= mountain_height <= 10^5`
- `1 <= worker_times.length <= 10^4`
- `1 <= worker_times[i] <= 10^6`
