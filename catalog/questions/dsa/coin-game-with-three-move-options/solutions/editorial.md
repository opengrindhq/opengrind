## Play every game to the end

A take that looks good now may hand the other player the win. So how do you judge a move without knowing how the rest of the game goes?

Start with what we do know. With 0 coins left, the player to move can't move, and loses. Call a pile *losing* when the player to move from it loses, and *winning* when that player wins.

Any other pile is judged by its moves. After our move, the other player is the one to move from what is left. If some move leaves them a losing pile, we make it and win. If every move leaves them a winning pile, we lose.

That rule asks the same question about smaller piles, so a function can call itself. The picture below does this for 4 coins, with takes of 1, 2 and 5. It starts at the top and runs down to 0 before it can judge anything. Then the answers come back up.

<figure data-figure="asking"></figure>

It is correct, because every move that could matter is tried. But the same pile is reached by many orders of moves. Taking 1 and then 2 leaves the same coins as taking 2 and then 1.

Here the only repeat that costs any work is the pile of 1. But with takes of 1, 2 and 3, 20 coins need about 39,000 calls, and 40 coins need about 660 million. Each pile asks about up to three others, so the time is O(3ⁿ) at most. The calls go `n` deep, which is O(n) space.

## Fill the answers from zero up

Who wins from a pile depends only on how many coins it has. It doesn't matter how the game got there. So each pile needs judging once, and there are only `n + 1` of them.

Go from the smallest pile up, and write each answer down. Every move leaves a smaller pile, so the answers we look up are already there.

The picture below does this for 7 coins, with takes of 1, 3 and 4. Read it one column at a time. The numbers are what each move leaves, and the bottom row says who wins. An orange number is a losing pile for the other player. One orange number makes the pile winning. If they are all blue, it is losing.

<figure data-figure="settle"></figure>

Pile 5 stops after two moves, because taking 3 already wins. Pile 7 has to check all three. They leave 6, 4 and 3, which are all winning for the other player. So X loses, and the answer is 0.

Settling small cases first and reusing their answers is called dynamic programming.

### Why it is correct

Pile 0 is losing by the rules. A pile is marked winning only when we have found a move that wins. It is marked losing only when every move that fits has failed. So each answer is right as long as the smaller ones are, all the way up to `n`.

### The single coin is a move too

The names `a` and `b` get all the attention, so the third move is easy to forget. The picture below runs that mistake on 4 coins, with takes of 2 and 5. Watch how one wrong answer spoils later ones.

<figure data-figure="no-single"></figure>

Check that a move fits before you look up its answer. In Python, a negative position reads from the end of the list and gives no error. With 2 coins and takes of 3 and 5, that slip returns 1, but the answer is 0.

### Cost

There are `n` piles with at most three moves each, so the time is O(n). The list holds one answer per pile, which is O(n) space.
