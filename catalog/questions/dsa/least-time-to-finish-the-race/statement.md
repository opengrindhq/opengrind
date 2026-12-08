A race has `num_laps` laps. Each entry `tires[i] = [f, r]` describes a tire. On that tire the first lap takes `f` seconds, and each lap after it takes `r` times as long as the lap before. So lap number `x` on that tire takes `f * r^(x - 1)` seconds.

You start the race on any tire you like. After any lap you may switch to any tire, including the one you are on, by waiting `change_time` seconds. You have an unlimited supply of every tire, and each switch gives you a fresh copy of that tire, so its first lap takes `f` seconds again.

Return the least total time, in seconds, to finish all `num_laps` laps.

## Constraints

- `1 <= tires.length <= 10^5`
- `tires[i].length == 2`
- `1 <= f, change_time <= 10^5` (for every tire, `f` is its first entry)
- `2 <= r <= 10^5` (for every tire, `r` is its second entry)
- `1 <= num_laps <= 1000`
