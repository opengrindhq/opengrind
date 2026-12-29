## Fill in every chain of wins

A player can be placed against someone they never met. The matches don't say so; a chain of wins does, and it can run through many players.

The tempting shortcut is to ignore chains. It calls a rank known only when the player has met everyone else. The picture below tries that on the fourth example. Watch players 1, 2 and 3: none of them met everyone, yet each one's place is certain.

<figure data-figure="only-met"></figure>

So we need every link, not only the matches. Keep a table with a row and a column for each player. The cell in row `i`, column `j` is true when `i` is sure to finish ahead of `j`. At first, only the matches are true.

### Join chains at the middle

A long chain is two shorter chains that meet at a player. If `i` is ahead of `mid`, and `mid` is ahead of `j`, then `i` is ahead of `j`.

Let each player take one turn as `mid`. Its column says who is ahead of it, and its row says who is behind it. Everyone in the first group is ahead of everyone in the second.

The picture below fills the table for the fourth example. Watch player 3's turn. Player 0 goes ahead of player 1, three matches away, by joining only two halves.

<figure data-figure="middle-turns"></figure>

A table of who can reach whom is called the transitive closure. Filling it one middle at a time is Warshall's algorithm, the yes-or-no form of Floyd-Warshall.

### Count who is placed

Now each player needs one look at its column and its row. No two players can each be ahead of the other, because the wins never form a cycle. So nobody is counted twice, and we can add the two counts.

If they add up to `n - 1`, everyone else is placed. We then know exactly how many finish ahead, and that is the rank. If they add up to less, someone could be on either side, and the rank is unknown.

<figure data-figure="count-placed"></figure>

Both directions count. Player 1 is ahead of nobody, but its rank is known: last.

### Why no chain is missed

Take any chain. At the start, each of its steps is a match, so each step is a true cell.

When one of its middle players takes its turn as `mid`, the player just before it and the player just after it are joined. So the chain can skip `mid`, and every step left is still a true cell. This works in any order of turns. After the last turn, every middle player is skipped. Only the two ends are left, and their cell is true.

This is why `mid` must be the outermost loop. Suppose we pick a pair first and try every middle for it. In the fourth example, the pair 0 and 1 comes up before 3 is known to be ahead of 1, and before 0 is known to be ahead of 2. No middle works, and the pair is never tried again. That version returns 2 instead of 3.

### Cost

There are `n` turns, and each marks at most `n × n` cells. The count afterwards reads `n × n` more. So the time is O(n³), about a million steps for 100 players. The table takes O(n²) space.

You could instead walk the arrows from each player, once forwards and once backwards, and count who you meet. With `m` matches that is O(n × (n + m)) time. It is the better choice when there are many players and few matches. When nearly every pair has met, it costs the same as the table.
