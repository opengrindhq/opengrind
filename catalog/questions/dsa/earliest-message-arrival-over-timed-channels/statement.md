There are `n` processes, numbered from 0 to `n - 1`, and a list of channels. Each channel is `[a, b, t]`. It links processes `a` and `b` in both directions, and it opens at time `t`. From then on it stays open.

Crossing an open channel takes no time. A message that reaches a process before a channel opens can wait there until it does.

A message starts at process `source` at time 0. Return the earliest time it can reach process `dest`, or -1 if it can never get there. If `source` equals `dest`, return 0.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100000`
- `0 <= channels.length <= 200000`
- `channels[i]` is `[a, b, t]` with `0 <= a, b < n`, `a != b`, and `0 <= t <= 10^9`
- Two processes may share more than one channel.
- `0 <= source, dest < n`
