There are two rooms. Room one has baskets with sizes given by `room1`, and room two has baskets with sizes given by `room2`. Each basket holds a positive number of footballs.

Two players play one round. They take turns, and the first player moves first. A turn means choosing a basket in your own room and removing a positive number of footballs from it. A player who cannot move on their turn loses.

Before a round starts, you assign one player to room one and the other player to room two. You want the first player to win, and both players play optimally.

Return `true` if you can make the first player win, and `false` otherwise.

## Constraints

- `1 <= room1.length, room2.length <= 10^5`
- `1 <= room1[i], room2[i] <= 10^9`
