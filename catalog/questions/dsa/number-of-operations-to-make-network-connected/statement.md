We have `n` computers labelled `0` through `n - 1`. Some pairs of computers are joined by a cable. `connections[i] = [a, b]` means cable `i` joins computer `a` and computer `b`. No cable joins a computer to itself, and no two computers share more than one cable.

Two computers are connected when messages can travel between them, directly or through other computers. The network is connected when every computer can reach every other one.

One move takes a cable that is already in place, unplugs it from the two computers it joins, and plugs it in between two computers that do not share a cable.

Return the fewest moves needed to make the network connected. If it cannot be done, return `-1`.

## Constraints

- `1 <= n <= 10^5`
- `1 <= connections.length <= 10^5`
- `connections[i].length == 2`
- `0 <= a, b < n` and `a != b`
- No two cables join the same pair of computers.
