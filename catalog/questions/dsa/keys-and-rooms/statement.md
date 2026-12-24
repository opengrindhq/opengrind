There are `n` rooms, numbered from 0 to `n - 1`. Room 0 is open, and you start there. Every other room is locked.

Room `i` holds the keys listed in `rooms[i]`. Key `k` opens room `k`. When you enter a room, you can take all its keys. You keep every key you take, and a room you have opened stays open.

Return `true` if you can enter every room, and `false` otherwise.

<figure data-figure="question"></figure>

A room may hold no keys, or a key to itself. Keys to the same room may lie in several rooms.

## Constraints

- `2 <= n <= 1000`, where `n` is the length of `rooms`.
- The total number of keys across all rooms is at least 1 and at most `3 * 10^3`.
- Every key is a room number between `0` and `n - 1`.
- The keys inside any one room are all different.
