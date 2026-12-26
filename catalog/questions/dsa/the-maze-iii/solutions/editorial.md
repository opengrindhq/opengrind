## Shortest route with the smallest letters

Two routes can be equally short, and only one is the answer. So the distance alone can't pick it: the letters have to be compared too.

The ball only chooses a direction where a roll has ended. So the places worth searching are the start and the cells where rolls end. Each leads to at most four others, and each roll costs the cells it covers.

The hole changes one rule. A ball that rolls over it drops in, so that roll ends at the hole, with or without a wall behind it.

### Why the first route isn't enough

A natural first try always takes the shortest waiting route. It replaces a route on a cell only when a shorter one turns up. That finds the right distance.

The picture below runs it on the first example. Each cell shows the distance and the letters of the route kept there, and `∞` means no roll has ended there. The word `hole` stands beside the hole, on the wall. Watch what is written there.

<figure data-figure="first-kept"></figure>

The hole gets `rd` first, at 2 + 2 = 4. Later `drd` arrives at 1 + 2 + 1 = 4. It isn't shorter, so the search ignores it and returns `rd`. But `drd` comes first in the alphabet.

### Compare the distance, then the letters

Keep both on each cell, and compare them in that order. A shorter route always wins. When two tie, the one with the smaller letters wins, even if it arrives later. Take the waiting routes in the same order.

The picture below runs the same maze again. This time `drd` replaces `rd`.

<figure data-figure="best-route-first"></figure>

This is Dijkstra's algorithm with a pair as the distance. The waiting routes sit in a priority queue, a list that always hands back its smallest item. In code it is usually a heap.

When a route is replaced, its old entry stays in the heap. If it comes out later, it no longer matches the route on its cell, so skip it.

### Why it is correct

Every roll adds at least one cell. So a route still waiting can only lead to longer ones, and the one we take is final.

Keeping only the best route to each cell is safe too. Take two equally short routes to the same cell, and add the same rolls to both. The one that was first in the alphabet is still first. They differ at some letter, and what comes after it can't change that.

Two traps remain. Compare whole routes, not their last letters: `drd` beats `rd` on its first letter. And test for the hole on every cell of a roll. A search that only looks where a wall stops the ball returns `impossible` here, because the ball never stops on the hole.

### When to stop

Return when the hole is taken, not when it first gets a route. On the first example, returning too early gives `rd`. If the heap runs empty first, the answer is `impossible`.

### Cost

Take a maze with `m` rows and `n` columns, and let `L` be the number of letters in the longest route.

- **Rolling:** each of the `m × n` cells is rolled from at most once. Its four rolls cross at most `m` cells up and down and `n` cells left and right. That is O(m n (m + n)).
- **The heap:** each cell adds at most four entries. Adding or taking one compares about log(m n) routes, letter by letter. That is O(m n L log(m n)).

The time is the sum of the two. Each cell and each entry holds a route's letters, so the space is O(m n L).
