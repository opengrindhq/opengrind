An ant is adding `n` new rooms to its colony. The rooms are numbered from 0 to `n - 1`, and room 0 is already built. For every other room `i`, `prev_room[i]` names the room that must be built before room `i`, and the two rooms are joined directly. `prev_room[0]` is -1.

The ant builds one room at a time. A room can be built once the room it is joined to, `prev_room[i]`, is already built. Every room can be reached from room 0 through these joins.

Return the number of different orders in which the ant can build all the rooms, modulo `10^9 + 7`.

## Constraints

- `n == prev_room.length`
- `2 <= n <= 10^5`
- `prev_room[0] == -1`
- `0 <= prev_room[i] < n` for every `i` from 1 to `n - 1`
- Every room can be reached from room 0 through the joins.
