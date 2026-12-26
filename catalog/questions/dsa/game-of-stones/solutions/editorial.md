## Decide every pile from the smallest up

A big pile allows a huge number of games, so we can't play them all out. But who wins depends only on how many stones are left, not on how the players got there.

Start from the smallest pile. With 0 stones there is no move, so the player to move loses. Every turn leaves a smaller pile. So if we decide the piles in order, every pile a turn can leave is already decided.

**A pile wins if some move leaves the opponent a pile that loses.** If every move leaves a pile that wins, the pile loses. One good move is enough to win, but a loss means checking every move.

Step through the picture, which decides the piles up to 6. The arrows show every pile a move can leave. Watch 3: both its arrows reach green piles, so 3 loses. Then watch 5 use that.

<figure data-figure="smaller-first"></figure>

Storing the answers to smaller cases and building up from them is dynamic programming.

It is correct because each answer reads only piles already decided, and every legal move is tried. The slip to avoid is trying only even numbers. Taking one stone is always allowed, and a pile of 1 wins only because of it.

A pile of `m` stones has about `m / 2` moves. Adding that up to `n` gives O(n²) time for each pile in the list, and O(n) space. A billion stones would need about 10¹⁷ checks, far too slow.

## Check for a pile of three

In the picture above, 3 is the only pile with stones in it that loses. If that holds for every size, there is no need to decide the smaller piles at all.

It does hold. The picture below sorts every pile into three groups. Watch where each group's arrows end.

<figure data-figure="only-three"></figure>

**One stone, or an even pile:** take it all. The opponent has no move.

**Three stones:** you must leave 2 or 1, and the opponent takes the rest.

**An odd pile of five or more:** it is 3 plus an even number. Take that even number, and the opponent is stuck with 3.

Every pile is in one of these groups, so nothing is missed. The second player wins exactly when the pile is 3.

Two guesses come close:

- **"Every multiple of 3 loses."** This copies the 3 without its reason. It fails on 6, which can be taken whole, and on 9, where taking 6 leaves 3.
- **"Every odd pile up to 3 loses."** It fails on 1, because the first player takes the only stone.

The answer for each pile is one check, `n == 3`. That is O(1) time for each pile, however big it is. Beyond the list of answers, it needs O(1) space.
