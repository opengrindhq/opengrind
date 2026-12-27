Server `i` can hold `capacities[i]` units of load, and it now holds `loads[i]`. A server is overloaded when its load is more than its capacity. It has spare room when its load is less.

Every unit above a server's capacity must move to a server with spare room. A unit moves once, straight to its new server. Moving it from server `i` to server `j`, in either direction, has latency `|i - j|`. No server may take in more units than its spare room.

Choose the moves so that the largest latency of any moved unit is as small as possible. Return that latency.

- If no server is overloaded, return 0.
- If the extra units can't all be moved, return -1.

The picture below shows the first example, with the overloaded servers tinted.

<figure data-figure="question"></figure>

## Constraints

- `2 <= capacities.length == loads.length <= 10^5`
- `0 <= capacities[i] <= 10^4`
- `0 <= loads[i] <= 10^4`
