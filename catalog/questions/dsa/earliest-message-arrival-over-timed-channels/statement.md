There are `n` processes, numbered from 0 to `n - 1`, and a list of channels. Each channel is `[a, b, t]`: it links processes `a` and `b` in both directions, and it can carry a message only from time `t` onward. Crossing a channel takes no time. A message that reaches a process before one of its channels opens waits there until the channel opens.

A message starts at process `source` at time 0. Return the earliest time it can reach process `dest`. If there is no way to reach `dest`, return -1. If `source` equals `dest`, return 0.

## Constraints

- `2 <= n <= 100000`
- `0 <= channels.length <= 200000`
- `channels[i]` is `[a, b, t]` with `0 <= a, b < n`, `a != b`, and `0 <= t <= 10^9`
- `0 <= source, dest < n`
