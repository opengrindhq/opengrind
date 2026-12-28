## Play out every erase and every reply

An erase can look harmless and still lose, because the other player answers it. So we can't judge one erase alone. We have to know who wins from the board it leaves.

The two rules are really one. A board with XOR 0 is a win for the player to move. Leaving XOR 0 loses because it hands the other player that win.

Every other board follows from the boards one erase later. If some erase leaves the other player on a losing board, the player to move wins. If no erase does, they lose.

The picture below plays out the first example, `[6, 6, 9]`. Watch the boards turn green or red from the bottom up.

<figure data-figure="every-game"></figure>

Every reply is covered, so the answer is right. But `n` numbers can be erased in up to `n!` orders, so the time is O(n!). Most of those boards are tiny, so the work on each one doesn't change that. Up to `n` boards are open at once, each holding up to `n` numbers, so the space is O(n²). A board of 1,000 numbers is far out of reach.

## Play one game with any safe erase

Call an erase safe if it leaves an XOR other than 0. A player with no safe erase loses. So the question is who runs out of safe erases first.

Suppose a player faces an even count of numbers, and the XOR isn't 0. Could every erase leave 0? The picture below lines up the four erases of the last example, `[4, 1, 2, 3]`.

<figure data-figure="one-copy-left"></figure>

With an even count, each number sits in an odd number of rows. So the rows together always come to the board's own XOR, which isn't 0. **An even count with a nonzero XOR always has a safe erase.**

An odd count has no such promise. Each number then sits in an even number of rows, and everything cancels.

Each erase removes one number, so the count switches between even and odd. If Alice starts with an even count, she has one on every turn, and she never gets stuck. Bob always has an odd count. He gets stuck by the time one number is left, if not before. If Alice starts with an odd count, the two swap places: Bob never gets stuck, and she does.

So it doesn't matter which safe erase anyone makes. One game is enough, and the picture below plays it. Watch the count each player faces.

<figure data-figure="one-game"></figure>

Each of up to `n` turns looks at up to `n` numbers, so this takes O(n²) time. Marking the erased numbers takes O(n) space.

## Check the XOR and the count

That game always ends the same way, so we don't need to play it. Two facts about the starting board decide it:

- If the XOR is 0, Alice wins before anyone erases.
- Otherwise, the player who starts with an even count wins. That is Alice when `n` is even, and Bob when `n` is odd.

The picture below checks both facts on the first example.

<figure data-figure="two-checks"></figure>

### The case that is easy to miss

It is tempting to look at the count alone. The board `[4, 9, 13]` breaks that. It has three numbers, but its XOR is already 0.

<figure data-figure="zero-at-start"></figure>

The other half is as easy to forget. On `[1, 2]` the XOR is 3, so checking only for 0 returns false. Alice wins, because she starts with an even count.

### Cost

One pass works out the XOR, so this is O(n) time. It keeps one number, so it is O(1) space.
