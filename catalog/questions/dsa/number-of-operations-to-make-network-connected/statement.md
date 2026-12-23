You have `n` computers, numbered `0` to `n - 1`, and a list of cables. `connections[i] = [a, b]` means cable `i` joins computers `a` and `b`. Messages can travel along a cable both ways.

The network is connected when every computer can reach every other one, directly or through other computers.

In one move, you unplug one cable and plug it in between any two computers that have no cable between them.

Return the fewest moves that make the network connected. If no number of moves can do it, return `-1`.

The picture below shows the first example: `5` computers in two separate groups.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `1 <= connections.length <= 10^5`
- `connections[i].length == 2`
- `0 <= a, b < n` and `a != b`
- No two cables join the same pair of computers.
