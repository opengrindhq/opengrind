## Play every line of the game

A turn does two things. It takes stones now, and it decides what the other player can reach next. The second part is easy to miss.

The picture below shows the last example with both players always taking the most stones they can reach. Alice's first grab is only one stone bigger, and it costs her the pile of 20.

<figure data-figure="most-now"></figure>

So we must judge a turn by what it leaves. After Alice moves, Bob plays the same game on the rest of the row, and he plays it well. Every stone he doesn't get is hers. So a choice of `X` is worth:

> the stones left − what the other player gets from the row after `X` piles

Try every `X` from 1 to `2M`, and keep the largest. To find what the other player gets, ask the same question again on the shorter row, with the new `M`. It ends when no piles are left, which is worth 0.

The picture below does this for the last example. Follow each blue box: it is what the turn leaves the other player. Watch for the box that comes up twice.

<figure data-figure="every-game"></figure>

This is correct, because every line of play is tried and both sides always choose their best. But a row of 20 piles makes 394,261 calls, and 30 piles make over 378 million. In the worst case the calls about double with each extra pile. That is O(n · 2^n) time, and O(n) space for the calls in progress.

## Fill a table of states from the end

Two boxes in that picture held the same pile and the same `M`, and they got the same answer. Earlier turns don't matter. The piles left and `M` are all we need to know, so each such pair needs solving only once.

Let `best[i][m]` be the most stones the player to move gets from pile `i` onward when `M` is `m`. Let `rest[i]` be the stones from pile `i` to the end. Then `best[i][m]` is the largest value of this, over every `x` allowed:

`rest[i] - best[i + x][max(m, x)]`

The row only gets shorter, so fill the table from the last pile back to the first. Every box a turn reads is then already final. The answer is `best[0][1]`: the whole row, with `M` at 1. Solving each smaller case once and building on it is called dynamic programming.

Step through the picture. The blue and orange boxes are what the first `M` column reads: one pile taken, or two. The player keeps the choice that leaves the other player less.

<figure data-figure="states"></figure>

### Why both facts are needed

Look at the row for piles 1, 1, 20. With `M` at 1 the player to move gets 2. With `M` at 2 they take everything, 22. An answer stored for the position alone would mix these up. On `piles = [5, 6, 1, 7, 7]` that mistake returns 18, but the answer is 13.

`M` also never shrinks. After a turn it is `max(m, x)`, not `x`. Using `x` alone gives 29 for the piles 1 to 10 in order, and the answer is 26.

### Cost

There are about n² boxes, one for each position and each `M`. Each tries at most n values of `x`, so the time is O(n³). For 100 piles that is under a million steps. The table takes O(n²) space.
