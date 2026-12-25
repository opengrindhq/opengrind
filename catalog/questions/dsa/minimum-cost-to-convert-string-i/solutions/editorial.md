## A fresh search for every position

A position may reach its letter through other letters, and a longer chain can cost less than one direct change.

No position affects another. So the least total is the cheapest price of each position, added up. One position's price is a shortest path: the letters are the points, and each change is a one-way arrow with a cost.

The plain way is to run one shortest-path search per position, starting from the letter it holds. The picture below does that on the first example. Watch the rows of the table as they fill in.

<figure data-figure="every-search"></figure>

It is correct, and it does the same work over and over. Two of the three positions hold `a`, so two searches fill in the same row. A string can have 100,000 positions, and each search may read all 2,000 changes. That is up to 200 million changes to read, too slow in Python. With `n` positions and `m` changes, the time is at most O(n · m log m).

## One search for each letter

A search depends only on the letter it starts from. There are just 26 letters, so 26 searches are enough, however long the string is.

Run one from each letter and keep every row. This version uses the simplest search, called Bellman-Ford. It goes over the whole list of changes, writes down any cost that drops, and repeats until none does. A cheapest chain never visits a letter twice, so it has at most 25 changes, and the passes must end.

The 26 rows make a table: the row is the letter we have, the column the letter we want. Each position then reads one cell.

Filling the table takes O(26 · 26 · m) time at worst, about 1.4 million steps for 2,000 changes. Reading it takes O(n). The table, the changes and the strings take O(26² + m + n) space.

## Let each letter take a turn as a stop

The table can also be filled all at once, with no searches. Any chain from `i` to `j` through `k` is a way to `k`, then a way on from `k`. If both parts are in the table already, one sum prices the whole chain.

So start with the direct changes. Then let each letter `k` take a turn as a stop. For every pair, keep the smaller of `dist[i][j]` and `dist[i][k] + dist[k][j]`.

The picture below builds the table for the first example. Watch row `a`, column `d`: the direct change puts 9 there, and a chain of three changes later beats it with a single sum.

<figure data-figure="turns"></figure>

This is called Floyd-Warshall. Now every position reads one cell, and a cell still at ∞ means the answer is `-1`.

<figure data-figure="add-up"></figure>

### Why no chain is missed

Take the cheapest chain for any pair, and look at the letter inside it that has its turn last. By that turn, the parts on both sides are already in the table at their cheapest, and the sum joins them. Costs are never negative, so going round in a circle never helps.

The stop must be the outermost loop. If you settle one pair at a time instead, its parts may not be known yet.

### The traps

- **Only direct changes.** On `chain-three` no direct change goes from `a` to `c`, but the chain through `b` costs 5.
- **Reading a change backwards.** On `reversed-only` the one change runs from `b` to `a`, so turning `a` into `b` is impossible.
- **Skipping a position that can't be fixed.** On `skip-unreachable` one position costs 4 and the other can never be fixed. The answer is `-1`, not 4.

The total can pass 2 trillion, so use a 64-bit integer in C++ and Java.

### Cost

Filling the table takes 26 × 26 × 26 steps, about 17,600, plus one look at each change. Each position is then one lookup. That is O(26³ + m + n) time. The table and the two strings take O(26² + n) space.
