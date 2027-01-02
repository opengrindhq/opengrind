There are two rooms with baskets of footballs. `room1[i]` and `room2[i]` are the number of footballs in each basket of room one and room two.

You put the first player in one room and the second player in the other. Each player stays in their own room for the whole game.

<figure data-figure="question"></figure>

The players take turns, and the first player moves first. On a turn, a player picks one basket in their own room and removes one or more footballs from it. A player who can't move on their turn loses. Both play as well as possible.

Return `true` if you can choose the rooms so that the first player wins, and `false` otherwise.

## Constraints

- `1 <= room1.length, room2.length <= 10^5`
- `1 <= room1[i], room2[i] <= 10^9`
