## Play the round one football at a time

Each player has many possible moves, so it looks as if we must search them all. But look at what a move can do. It only takes footballs from the player's own room, so it never helps or hurts the other player.

So the only way to win is to last longer than the other player. Every turn must take at least one football. Taking exactly one makes them last as long as possible, and it doesn't matter which basket it comes from.

Now there is nothing left to search. Copy the baskets and act the round out, one football each, until somebody can't move. We don't know which room suits the first player, so try both ways.

The picture below plays the second example, with the first player in room one. Each step is one turn for each player. Watch the second player's row stop first.

<figure data-figure="play"></figure>

This is correct, but slow. Let `t` be the number of footballs in the smaller room. A round lasts about `t` turns each, and `t` can reach 10^14. The time is O(n + m + t), and the copies take O(n + m) space.

## Compare the room totals

We don't need to play the turns to count them. One football is one turn, so a room lasts as many turns as it has footballs. A basket of 5 adds 5 turns in one step.

Add up each room, then give the first player the room with the larger total. The picture below counts the same example. Each step reads one basket and fills in all its turns at once.

<figure data-figure="count-turns"></figure>

Room one lasts 5 turns and room two lasts 3, so the first player takes room one and wins.

### Why it's correct

Say the first player has the larger room and takes one football a turn. The second player can't last more turns than their own total, whatever they do. So they get stuck while the first player can still move.

Equal totals are the trap. Both players last the same number of turns, but the first player always moves first. So the first player is also the first to have nothing left. Swapping the rooms gives the same totals, so it doesn't help. The picture below shows this on the first example.

<figure data-figure="equal-rooms"></figure>

So the first player can be made to win exactly when the two totals differ.

### Why not XOR

In the classic game of Nim, both players take from the same baskets, and the XOR of the sizes decides who wins. Here nobody shares a basket, so that rule doesn't apply. Take `room1 = [1, 2, 3]` and `room2 = [6]`. The XORs are 0 and 6, which differ, but both rooms hold 6 footballs. The answer is `false`.

### Cost

We read each basket once, so the time is O(n + m). Two totals are all we store, so the space is O(1). A total can reach 10^14, so in C++ and Java it needs a 64-bit integer.
