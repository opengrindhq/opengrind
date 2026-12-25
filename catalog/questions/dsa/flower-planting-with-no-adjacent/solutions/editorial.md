## Plant in order with the lowest free type

A type that suits one garden can block another. So it is natural to worry that an early choice will leave a later garden with nothing to take.

The simplest way is to try every planting and check its paths. Each garden has 4 choices, so 20 gardens already make about a trillion plantings. With 10,000 gardens, this never ends.

But look at one garden. It has at most three paths, so its neighbours hold at most three different types. **There are four types, so at least one is always free.** No earlier choice can take that away. We can plant the gardens one at a time and never go back.

So plant garden 1, then garden 2, and so on. For each one, cross out the types its planted neighbours have. Then take the lowest type left. An empty neighbour blocks nothing, because it will choose later and avoid this garden's type.

The picture below runs this on five gardens. Watch garden 5: its three neighbours have three different types, the worst that can happen.

<figure data-figure="plant"></figure>

Taking a choice that is safe now and never undoing it is called a greedy algorithm. Giving each node a label that differs from its neighbours' is called graph coloring.

### Why the planting is valid

Every path has one garden that is planted second. When that garden chooses, it sees the type at the other end and avoids it. The type at the other end never changes afterwards. So each path is right from that moment on.

### Three types are not enough

"Three neighbours" makes it tempting to use three types. But three neighbours can block all three, as garden 5 shows. On `three-color-trap`, a version with only types 1 to 3 has nothing left for garden 5. One more type than the most neighbours is what makes this work.

### Write each path in both lists

First we build a list of neighbours for each garden. This is called an adjacency list. A path `[x, y]` must go into both lists: `y` into the list of `x`, and `x` into the list of `y`.

The picture below shows a run that writes only the first half. Each red path joins two gardens of the same type.

<figure data-figure="one-end"></figure>

In this example the first garden of each path always has the lower number. So a one-sided list names only gardens that are still empty, and nothing ever looks blocked.

### Cost

Building the lists reads each of the `m` paths once. Then each garden looks at no more than three neighbours and four types, which is constant work. The time is O(n + m).

The lists hold every path twice, and the answer holds one type per garden. The space is O(n + m).
