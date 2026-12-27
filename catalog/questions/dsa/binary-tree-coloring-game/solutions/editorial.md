## Play out every start

Player 1 already holds `x`. You get one free pick, and it decides the whole game. Which node should it be?

The simplest way is to try them all. For each start `y`, work out who ends with each node.

Only one path joins two nodes of a tree. So both players first run toward each other along the path between `x` and `y`. Each node a player passes seals off everything behind it, and those nodes can wait. In the end each node belongs to whoever started nearer to it. On a tie player 1 gets it, because player 1 moves first.

So the code spreads both colors in rounds. In each round red takes every free node it touches, then blue does the same. It is a shortcut for the real turns, and it ends with the same colors.

The picture below plays every start on the second example. Watch the node just above the red one: who takes it decides nearly everything.

<figure data-figure="every-start"></figure>

Only one start wins, the 2. Every other start above the red node leaves the 2 free, and red takes it on the next move.

There are `n - 1` starts. Each can take up to `n` rounds, and a round looks at up to `n` nodes. That is O(n³) time at worst, and O(n) space. It is fast enough for 100 nodes. But it plays out every game, when one count can tell you who wins.

## Count the three parts around x

Player 2 can never pass through `x`. So blue stays inside the piece of the tree it starts in. Taking `x` leaves at most three pieces: one below its left child, one below its right child, and everything above it.

Each piece has a single node that touches `x`. If player 2 starts on that node, red can't get in, and blue has the whole piece. That is the most any start in the piece can give.

The picture below colors the three pieces, then marks the winning start in purple.

<figure data-figure="three-pieces"></figure>

So there is no game left to play. **Player 2 wins exactly when the biggest of the three pieces holds more than half of all the nodes.**

One walk measures them all. The size of a subtree is the number of nodes in it: one for its top node, plus the sizes of its two sides. A walk that finishes children before their parent is called a post-order traversal. When it reaches `x`, the sizes of its two sides are the two pieces below.

The piece above needs no walk of its own. It is what remains: `n - 1 - left - right`, where the 1 is `x` itself.

The picture below runs this on the same example. Watch the table fill at the red node, and again at the end.

<figure data-figure="count-pieces"></figure>

### Why it is correct

Blue can't leave its piece, so no start gives more than the biggest piece. Starting next to `x` gives exactly that many. Player 1 then gets every other node.

Don't forget the piece above. When `x` is a leaf, both pieces below it are empty and everything lies above. On the tree `[1, 2, 3, 4, 5]` with `x = 4`, a version that looks only below `x` answers false. The right answer is true.

"More than half" matters too. The picture below runs a version that also accepts half of `n`, rounded down.

<figure data-figure="just-short"></figure>

Since `n` is odd, half of it rounded down is always one node short of a win.

### Cost

The walk visits each node once, so this is O(n) time. The recursion goes as deep as the tree, so it is O(h) space, where `h` is the height. On a tree that is one long line, `h` is `n`.
