## Try every set of open branches

Closing a branch takes away more than the branch. Every route that stopped there is gone too, so the other branches can end up farther apart.

Start with what is easy. A branch is either open or closed, so there are `2^n` sets. With at most 10 branches that is 1,024. We can afford to check every one, and only need a way to measure distances inside a set.

### Why one measurement is not enough

A tempting shortcut is to measure all the distances once, with every branch open. Then each set only looks up its pairs in that table.

The picture below runs this on three branches in a line. Watch the step where the middle branch is closed and both ends are open.

<figure data-figure="one-map-for-all"></figure>

The table says the ends are 2 apart, but that way goes through a closed branch. The shortcut returns 8 on `trap-closed-hub`, and the answer is 7. Each set has its own roads, so each set needs its own distances.

### Measure one set

Keep a table `dist`, with a row and a column for each branch. Start from the roads alone: the shortest road for each joined pair, and `0` from a branch to itself. A pair with no road starts at infinity.

Then let each **open** branch take a turn as a stop. When branch `k` has its turn, a way from `i` to `j` may go through it. That way is `dist[i][k] + dist[k][j]` long. If it is shorter than `dist[i][j]`, write it down.

This is the Floyd-Warshall algorithm, run on the open branches only. A closed branch never gets a turn, so no distance can use it.

The set is valid when its farthest pair is at most `max_distance` apart. A pair that no open route joins stays at infinity, so it fails that test.

### Every set, one at a time

The picture below runs the whole method on the second example. The code writes a set as the bits of a number, `keep`: bit `i` is 1 when branch `i` is open. Counting from 0 to `2^n - 1` visits every set once.

Watch branches 0 and 2. They are 9 apart with branch 1 closed, and 5 apart with it open.

<figure data-figure="every-set"></figure>

So a set can fail while a bigger set that contains it is valid. That is why we can't skip the bigger sets once a small one fails.

### Why it is correct

Take the shortest route between two open branches that uses only open branches. Look at the last of its stops to get a turn. By then the parts on both sides of it are in the table, and that turn adds them up.

This needs the stop in the outermost loop. With the stop innermost, a pair can be settled before its parts are known. The test `six-ring-loose` catches that: it gives 29, and the answer is 32.

Each open set matches exactly one closed set, so counting valid open sets answers the question. The empty set and the single branches have no pair to check, and they count.

### Cost

There are `2^n` sets, and each takes at most `n³` checks. That is O(2^n × n³) time, about a million checks for 10 branches. The table for one set is thrown away before the next, so the space is O(n²).
