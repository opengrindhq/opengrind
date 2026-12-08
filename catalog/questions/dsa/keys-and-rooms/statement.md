There are `n` rooms, numbered from 0 to `n - 1`. You start in room 0, which is open. Every other room starts locked.

Room `i` holds the list `rooms[i]` of keys. A key with number `k` opens room `k`. When you enter a room you may take all of its keys, and you may use any key you hold to open its room. A room you have entered stays open.

Return `true` if you can enter every room, and `false` otherwise.

## Constraints

- `2 <= n <= 1000`, where `n` is the length of `rooms`.
- The total number of keys across all rooms is at least 1 and at most `3 * 10^3`.
- Every key is a room number between `0` and `n - 1`.
- The keys inside any one room are all different.
