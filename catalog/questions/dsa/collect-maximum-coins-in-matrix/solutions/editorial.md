## Search from each coin

A coin inside the grid may have coins beside it and still be out of reach. Its neighbours help only if they lead all the way to the edge. So one look at the four sides of a coin can't settle it.

Follow the coins instead. Take each coin in turn and search the coins joined to it side by side. If the search meets a coin on the edge, this one can be collected: start with the edge coin and work back along the chain. If the search runs out of coins first, this coin stays.

The picture below runs this on the last example. Rows and columns count from zero. Watch the chain on the right, and how many times it is walked.

<figure data-figure="each-coin"></figure>

Each coin on that chain walks back to the same coin in the top row. The search from row 2, column 4 goes over the whole chain again.

That repeated work makes this slow. A 400 by 400 grid could have empty cells all round its edge and coins everywhere inside. That is 158,404 coins, and each search would walk all of them. The time is O((mn)²) for `m` rows and `n` columns. The space is O(mn), for the coins one search has seen and its queue.

## Spread from the boundary

Every chain that lets you collect a coin begins on the edge. So don't ask each coin whether it can get to the edge. Start with the edge coins and work inwards, the way the collecting really goes.

Collect every coin on the four edges and put them all in a queue, a line where the first in is the first out. Take the front coin off and count it. Any coin on its four sides that isn't collected yet can be collected now, so mark it and add it to the back. When the queue is empty, the count is the answer.

The picture below runs this on the same grid. At each step, look at the sides of the coin just taken off. Watch which two coins are never collected, and why.

<figure data-figure="spread"></figure>

Growing outwards from a start like this is called a flood fill. Doing it with a queue makes it a breadth-first search. This one has many starts, one for each coin on the edge.

### Why it is correct

Take any coin you can collect. A chain of side-by-side coins joins it to the edge. The chain's first coin starts in the queue. Each coin taken off collects the next one, so the search gets to the end of the chain.

It collects nothing extra either. A coin joins only when it is on the edge or beside a collected coin, which is exactly the rule.

Three near-misses are worth running:

- **Stopping after one layer.** In test `interior-chain`, three coins run in from the left edge. Counting edge coins and their neighbours gives 2. The third coin is collected from the second, so the answer is 3.
- **Stepping across corners.** In test `diagonal`, the coins touch only at corners. The two on the edge are all you can collect, so the answer is 2, not 4.
- **Marking a coin only when it is taken off.** In test `full-3x3`, a coin can then join the queue several times and be counted more than once. Mark it as it joins.

### Cost

A coin is marked as it joins the queue, so it joins at most once and its four sides are checked once. Finding the edge coins takes one pass over the grid. The time is O(mn). The space is O(mn), for the marks and the queue.
