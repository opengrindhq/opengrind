An ant colony has `n` rooms, numbered from 0 to `n - 1`. Room 0 is already built, and the ant builds the others one at a time.

Each other room `i` is joined to one room, `prev_room[i]`, and can be built only after that room is built. The number `prev_room[i]` can be larger or smaller than `i`. `prev_room[0]` is -1.

<figure data-figure="question"></figure>

Return the number of different orders in which the ant can build all the rooms, modulo `10^9 + 7`.

## Constraints

- `n == prev_room.length`
- `2 <= n <= 10^5`
- `prev_room[0] == -1`
- `0 <= prev_room[i] < n` for every `i` from 1 to `n - 1`
- Every room can be reached from room 0 through the joins.
