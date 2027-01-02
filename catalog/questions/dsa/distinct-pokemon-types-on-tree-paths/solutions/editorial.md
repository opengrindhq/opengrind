## One stretch moved along a walk

One path is easy to check. The trouble is that there can be 100,000 queries, and one path can pass through all 10,000 cities.

### The plain way

Start at city 0 and note each city's parent, the next city on the way back to 0. For each query, climb from both cities until the climbs meet. Put every type on the way into a set, and its size is the answer.

There is one easy mistake: stopping at the city where the climbs meet without reading it. The picture below makes that mistake. Watch when it matters.

<figure data-figure="climb"></figure>

Even done right, this can take 100,000 × 10,000 steps, a billion. Many queries share cities, yet each one starts from nothing.

### Put the tree in a row

If each path were a stretch of one row, we could keep the count from the last query and change only what differs. So walk the whole tree, and write each city down when you enter it and again when you leave it.

<figure data-figure="walk"></figure>

Take the stretch from where the walk leaves `u` to where it enters `v`, with `u` the one entered first. A city passed on the way up is only left. A city passed on the way down is only entered. A side branch is entered and left, so its cities stand there twice.

<figure data-figure="stretch"></figure>

So a city in the stretch once is on the path. Only the meeting city is missing, and we add it by hand. If `u` itself is the meeting city, start where the walk enters `u` instead. Then nothing is missing.

### Move the stretch

Keep one stretch, and a tally of how many counted cities have each type. Moving an end by one position touches one city. If that city was in the stretch once, it stops counting; otherwise it starts.

<figure data-figure="slide"></figure>

### Choose a good order

All the queries are known at the start, so we can answer them in any order. The picture below uses four new queries on the same tree.

<figure data-figure="order"></figure>

The code goes one step further: in every second block the right end comes back down, so it needn't jump to the start again. Answering range queries in this order is called Mo's algorithm.

### Why it's correct

Each move keeps one fact true: a city counts exactly when it is in the stretch once. So when the stretch fits a query, the counted cities are the path without the meeting city. That city adds one only if its type has tally 0. On `star-six`, the query from 1 to 5 meets at city 0, whose type is already counted. Always adding one gives 3 there, not 2.

### Cost

The walk has 2n positions. Cut it into about √q blocks, each about 2n / √q long. Each query moves the left end by about one block at most. The right end crosses the walk about once for each block. Both come to about n√q moves. At the largest sizes that is roughly 13 million moves, not a billion.

Finding each meeting city by single steps would bring the long climbs back. So store where a climb of 1, 2, 4, 8 and so on roads lands from each city. Each climb then takes about log n jumps.

With the sort, the time is O(n√q + (n + q) log n + q log q). The stored jumps and the queries take O(n log n + q) space.
