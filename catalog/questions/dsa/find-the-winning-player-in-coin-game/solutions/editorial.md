## Play every turn

"Both play as well as they can" sounds as if we must search for clever moves. So first ask what a player can choose.

A turn takes exactly 115. Call the coins worth 75 big and the coins worth 10 small.

- With no big coin, small coins only make multiples of 10. They never make exactly 115.
- With one big coin, 40 is left. That is four small coins.
- With two big coins, the total is already 150, which is too much.

So only one mix works: one big coin and four small ones. Every turn is forced, and nobody has a choice to make.

That means we can just play the game. Keep the player to move and the other player. If there is a big coin and there are four small ones, take them and swap the two players. If not, the player to move is stuck, so return the other one.

The picture below plays the first example. Watch what is left on the third turn.

<figure data-figure="turn-by-turn"></figure>

The name to return is easy to flip here. The loop stops on the player who is stuck, and that player loses.

This takes one pass for each turn, so it is O(min(x, y)) time and O(1) space. With at most 100 coins of each kind, that is fast enough. But every pass does the same thing, which means we don't need the loop at all.

## Count the turns, then check odd or even

Every turn takes the same five coins. So the number of turns is settled before anyone plays.

Lay the coins out with one turn to a row, as in the picture below. Watch which rows are full.

<figure data-figure="rows-of-turns"></figure>

The big coins allow `x` turns. The small coins allow `y // 4` turns, since a part of four is no use. A turn needs both kinds, so the smaller number decides: `turns = min(x, y // 4)`.

Now use the order of play. Alice takes turns 1, 3, 5 and so on, and Bob takes 2, 4, 6. Whoever takes the last turn wins, because the other player is then stuck. So an odd count means Alice wins, and an even count means Bob wins. Whether a number is odd or even is called its parity.

Zero is even, and it fits too. In `example-3` there are only three small coins, so Alice can't take her first turn and Bob wins.

### Why it's correct

No player can change the count. Each turn must take one big coin and four small ones, whoever plays it. The game ends only when one kind is too short, and that happens after exactly `min(x, y // 4)` turns.

The common slip is to look at the big coins alone. With two big coins and four small ones, that counts two turns and returns Bob. But the small coins run out after one turn, so Alice wins. The test `two-gold-four-silver` catches it.

### Cost

One division, one comparison and one odd-or-even check, whatever the numbers are. That is O(1) time and O(1) space.
