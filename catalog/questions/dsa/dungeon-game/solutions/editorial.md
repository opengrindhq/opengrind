## Try every route

A potion helps only a hero who is still alive when he reaches it. So the final total of a route tells you little. What counts is the lowest point on the way.

Take one route and add up its rooms, starting from 0. If the lowest total is -2, a start of 3 leaves exactly 1 health at that point. So a route needs a start of `1 - lowest`, and never less than 1.

Which route, though? The picture below always steps to the better room it can reach. It ends up needing 18, and the answer is 17.

<figure data-figure="better-step"></figure>

No single step is safe to pick, so try every route. `walk(i, j, running, lowest)` carries the total and the lowest total along. At the last room it works out the start that route needs.

The picture runs this on the fourth example. Watch room 1, 1: it is reached twice, with different numbers each time.

<figure data-figure="every-route"></figure>

It is correct, because no route is skipped. But the number of routes can double with each move, so the time is O(2^(rows + cols)). A 200 by 200 grid would never finish. The calls waiting on each other take O(rows + cols) space.

## Work backwards from the bottom-right room

It would help to keep only the best way into each room. But what is best? In the picture above, one route enters the last room with a total of 3 and a lowest of -2. Another enters with a total of 4 and a lowest of -3. One has more health, the other had the milder low. Which one wins depends on the rooms still ahead.

So turn the question round. Ask what a room needs from the hero who arrives, not what the route so far has cost. That depends only on the rooms ahead, and it is one number.

Let `need[i][j]` be the least health on arriving at room `(i, j)` that still gets him to the end alive.

- He must leave the last room with 1.
- He must leave any other room with enough for the next one. He picks the move, so take the smaller need of the two.
- The room adds its value on the way. So he can arrive with `leave - dungeon[i][j]`, but never with less than 1.

Fill the grid from the last room back, right to left and bottom to top. Then both needs are ready before a room asks for them. Watch the potions: twice the sum falls below 1, and the need stays at 1.

<figure data-figure="need"></figure>

Building each answer from smaller answers already kept is called dynamic programming.

### Why nothing is missed

Every route from a room goes on through the room below or the room to the right. Both needs are already the least possible. So the smaller one, corrected for this room's value, can't be beaten.

The floor of 1 is the trap. On the fourth example, room 1, 0 comes to -1 without it. That says a dead hero may walk in and be saved by the potion. Carry on like that and the first room comes to 0, but the answer is 3.

Going forwards has a trap of its own. Keep only the route with the highest low point into each room, and the first example gives 5. The answer is 3.

### Cost

Each room takes one comparison and one subtraction, so the time is O(rows × cols). The grid of needs takes O(rows × cols) space.

A room reads only the row below and the place to its right. So one row, written over from right to left, is enough if you want O(cols) space.
