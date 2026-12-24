## Search the chain for each query

A course may have to come before another without any pair saying so. The link can run through several courses in between, and we don't know which.

Draw an arrow for each pair, from the course that comes first. Now course `u` must come before course `v` exactly when a walk along the arrows from `u` arrives at `v`.

So the plain way is to take one query at a time and walk. Start at `u`, follow every arrow, and mark each course seen so none is walked twice. If the walk meets `v`, the answer is true. If it runs out of arrows, the answer is false.

The picture below answers the four queries of the third example. Watch the second and third: both walk from course 3.

<figure data-figure="walks"></figure>

Nothing is kept between queries, so the same ground is covered again and again. One walk can follow all `p` pairs, so `q` queries take O(q × (n + p)) time for `n` courses. At the limits that is 10,000 walks over up to 4,950 arrows, so up to about 50 million steps. The arrows and the marks take O(n + p) space.

## Table of every pair

There are 10,000 queries, but 100 courses make fewer than 10,000 different pairs. So work out every pair once, and each query is then one look at a table.

Start with the listed pairs marked true. Longer chains can be built from shorter ones: if `start` reaches `mid`, and `mid` reaches `end`, then `start` reaches `end`. We call `mid` the middle stop.

Let each course take one turn as the middle stop. On its turn, find every course that reaches it and every course it reaches. Then mark every pair made of one from each group.

The picture below runs this on the third example. The blue cells in the stop's column show who reaches it. The pink cells in its row show who it reaches. Green cells are the pairs that turn true. Watch course 2's turn: it finds a chain of three arrows, from 0 to 4, by joining only two halves.

<figure data-figure="turns"></figure>

A table that says which nodes reach which is called the transitive closure of the graph. Filling it one middle stop at a time is Warshall's algorithm. It is the yes-or-no form of Floyd-Warshall, which finds shortest distances.

### Why nothing is missed

After some courses have had their turn, the table knows every chain whose middle courses are all among them. At the start, that is just the listed pairs.

Now course `mid` takes its turn. A new chain through it is one half that ends at `mid` and one half that starts there. There are no cycles, so `mid` isn't inside either half. Both halves use only earlier stops, so both are already in the table, and this turn joins them. After the last turn, every course has been allowed, so every chain is there.

### The loop order that breaks it

The middle stop must be the outermost loop. It is tempting to pick a pair first, then try every stop for it. The picture below does that on the test `jumbled-chain`, a chain that runs 0, 3, 2, 1.

<figure data-figure="too-early"></figure>

The pair 0 and 1 is settled before either half it needs is known, and it is never tried again.

### Cost

There are `n` turns, and each marks at most `n × n` pairs. That is O(n³) time, about a million steps for 100 courses. Each query adds one lookup, so the total is O(n³ + q). The table takes O(n²) space.
