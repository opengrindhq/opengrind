A camel carries bananas along a straight road to a destination `distance` km away. You start with `bananas` bananas at the beginning of the road, and the camel is the only transport.

- The camel carries at most `capacity` bananas at a time.
- It moves in whole-km steps, forward or back. Each km it moves, in either direction, it eats one banana from its load. It can't move without one.
- At any whole-km point it can leave bananas on the road, and pick them up on a later trip.
- It doesn't have to come back after its last trip.

Return the most bananas that can reach the destination, or 0 if none can.

<figure data-figure="question"></figure>

## Constraints

- `0 <= bananas <= 100000`
- `3 <= capacity <= 10000`
- `0 <= distance <= 100000`
