## Play the game move by move

It looks as if each player must plan ahead, because every removal changes the row. So let's start by playing one game and watching what changes.

Keep the row as a list. On each turn, find the first piece the current player may take, remove it, and pass the turn. A player who finds nothing loses.

The picture below plays the fourth example. Watch the other player's pieces at each step.

<figure data-figure="play"></figure>

A removed A stood between two A pieces, and those two close up. So every B keeps the neighbours it had. Bob's options are exactly what they were, and the same holds the other way round.

It also doesn't matter which piece a player takes. Any choice makes one of their own runs shorter by one. (A run is a stretch of equal pieces side by side.) So taking the first piece found is as good as any other choice.

This is correct but slow. There can be almost `n` turns, and each may scan the whole row and shift the list. That is O(n²) time, and O(n) space for the list.

## Count the triples of each colour

No move ever helps or hurts the other player. So how many moves does each player have in total?

Look at one run. Its two edge pieces have the other colour, or the end of the row, on one side. They can never be removed, so the run never disappears, and the runs around it never join. Every piece inside the run has its own colour on both sides until it is taken. So a run of `L` pieces, with `L` at least 3, gives exactly `L - 2` moves, in any order.

That means we can count the moves before the game starts. Each one is a piece in the middle of `AAA` or `BBB`. The picture below looks at every inner piece once. Watch the grey pieces: they stay for the whole game, and the coloured ones are the moves.

<figure data-figure="count"></figure>

Now the players just use up their moves in turn. Alice goes first, so she needs a move left when Bob has none. She wins only when her count is strictly larger. This is a greedy game with nothing to plan: every legal move is equally good.

### Where near-misses break

- **A tie is a loss for Alice.** In the third example, `AAABBB`, each player has one move. Alice uses hers, Bob uses his, and Alice is stuck.
- **Counting pieces is not counting moves.** `AAB` has more A than B, but no A can be removed, so Alice loses at once.
- **A long run is many moves.** In `AAAAABBB` both players have one run, but Alice has 3 moves and Bob has 1.
- **The ends have only one neighbour.** Start the loop at position 1 and stop one before the last. In `AABAA`, joining the ends into a ring would invent moves for Alice.

### Cost

The loop looks at each inner piece once and compares three characters, so it takes O(n) time. It stores two counts, so it uses O(1) space.
