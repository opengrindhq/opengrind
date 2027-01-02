## Find the first turn that can't be taken

This looks like a game of strategy, but nobody has a choice. Every turn takes a fixed number of stones: 10, then 9, then 8. So each pile has only one possible game, and we need to know where it stops.

The plain way is to follow the rules, one turn at a time. Remember three things: the stones left, what the next turn needs, and whose turn it is.

- If the pile has at least as many stones as the turn needs, take them. The next turn needs one fewer, and the other player is up.
- If it has fewer, stop. The player whose turn it is loses.

The picture below does this for the first example, `n = 30`. Each row is one turn, and it is as wide as the number of stones that turn needs. Watch for the first row the pile can't fill.

<figure data-figure="turn-by-turn"></figure>

The code stores whose turn it is as `bob_to_move`. It starts as false and flips after every turn taken. When the loop stops, the next turn can't be taken, and its player is stuck. So Alice wins exactly when `bob_to_move` is true, and that is what we return.

### Why it is correct

Each pass of the loop is one turn of the real game, with the same amount taken. There is no other way to play, so no other ending can be missed. Following the rules step by step like this is called simulation. The first turn that can't be taken ends the game, and its player loses.

Two small cases follow the same rule. With `n = 5`, the loop never starts: Alice is stuck at once, and the answer is false. With `n = 10`, she takes the whole pile. Bob needs 9, finds nothing and loses.

### The trap: looking only at the first turn

It is tempting to return true whenever `n` is at least 10. That only shows that Alice survives her first turn. The picture below goes on for the test `nineteen-trap`, where `n = 19`.

<figure data-figure="first-turn-only"></figure>

Bob's turn needs 9, and exactly 9 stones are left. A turn that takes the last stones still counts, so the comparison must be "at least", not "more than". Then Alice faces an empty pile.

Having more stones doesn't always help her either. She wins with 10 to 18 stones, loses with 19 to 26, and wins again from 27 to 33. Each time the pile covers one more turn, the winner changes.

### Cost

There is nothing faster to look for. The amount starts at 10 and drops by 1, so no game has more than 10 turns that take stones. With at most 50 stones there are at most 7, because the first eight turns need 52. That is O(1) time, and three values take O(1) space.

The loop also checks that the amount is above 0. These limits never reach that point, but the check keeps the loop from running forever on a huge pile.
