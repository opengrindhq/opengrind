A race has `num_laps` laps. Each entry `tires[i] = [f, r]` is a type of tire. Its first lap takes `f` seconds, and each lap after that takes `r` times as long as the one before. So lap `x` in a row on the same tire takes `f * r^(x - 1)` seconds.

You may start on any type of tire, at no extra cost. After any lap, you may spend `change_time` seconds to switch to a fresh tire of any type, including the type you are on. A fresh tire starts again at `f` seconds. Tires of every type never run out.

Return the least total time, in seconds, to finish all `num_laps` laps.

<figure data-figure="question"></figure>

## Constraints

- `1 <= tires.length <= 10^5`
- `tires[i].length == 2`
- `1 <= f <= 10^5`
- `2 <= r <= 10^5`
- `1 <= change_time <= 10^5`
- `1 <= num_laps <= 1000`
