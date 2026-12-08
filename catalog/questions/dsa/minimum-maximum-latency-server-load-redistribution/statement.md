Each server `i` has a capacity, `capacities[i]`, and a current load, `loads[i]`. A server is overloaded when its load is more than its capacity, and it has spare room when its load is less than its capacity.

Every unit of extra load on an overloaded server has to move to a server with spare room. Each unit moves once, directly. Moving a unit from server `i` to server `j` has latency `|i - j|`. No server may take in more than its spare room, so after all moves every server is at or below its capacity.

Choose the moves so that the largest latency among all moved units is as small as possible, and return that value. If no server is overloaded, return 0. If the extra load can't all be moved, return -1.

## Constraints

- `2 <= capacities.length == loads.length <= 10^5`
- `0 <= capacities[i] <= 10^4`
- `0 <= loads[i] <= 10^4`
