## Replay the timeline by hand

The times run up to a billion, so a slot for every unit of time is out of reach. Instead, look at the stretches between logs. Each stretch belongs to exactly one function: the one on top of the running calls. So a single pass that gives each stretch to its owner is enough.

## Keep the running calls and the next free time

Keep a stack of the calls that are running, and a number `free` for the first time not yet charged to anyone. Then:

- On a start log at time `t`, the gap from `free` to `t` belongs to the call on top, if there is one. Then push the new call, and set `free` to `t`.
- On an end log at time `t`, the stretch from `free` through `t` belongs to the call on top, so add `t - free + 1`. Pop it, and set `free` to `t + 1`, since the tick `t` is now used up.

A call that is not on top gets no time while another call runs above it. That is why the stack is enough: only its top changes.

Walk through `n = 3` with `logs = ["0:start:0", "2:start:1", "2:end:4", "1:start:5", "1:end:6", "0:end:7"]`:

| Log | Charged to | Amount | free after | Totals (0, 1, 2) |
|---|---|---|---|---|
| 0:start:0 | nobody | 0 | 0 | 0, 0, 0 |
| 2:start:1 | 0 | 1 - 0 = 1 | 1 | 1, 0, 0 |
| 2:end:4 | 2 | 4 - 1 + 1 = 4 | 5 | 1, 0, 4 |
| 1:start:5 | 0 | 5 - 5 = 0 | 5 | 1, 0, 4 |
| 1:end:6 | 1 | 6 - 5 + 1 = 2 | 7 | 1, 2, 4 |
| 0:end:7 | 0 | 7 - 7 + 1 = 1 | 8 | 2, 2, 4 |

The answer is `[2, 2, 4]`.

Each log is handled once, with constant work, so the time is O(L) for L logs, plus the space for the stack and the totals, O(n + L).
