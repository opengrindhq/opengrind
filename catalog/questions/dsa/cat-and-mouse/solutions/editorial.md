## Work backwards from the finished positions

The best move depends on what the other player does next, and that depends on the move after it. The chase can also go round for ever, so there is no last move to look ahead to.

The first idea is to play every line of the game forward, and to call it a draw when a position repeats. That is correct, but the lines branch at every move. The same positions are played out again and again, and the number of lines grows exponentially. Saving results on the way isn't safe either: a "draw" found because this line repeated may be a win when the position is reached another way.

There are not many positions, though. A position is three things: the Mouse's node, the Cat's node, and who moves next. With 50 nodes that is about 5,000. Some are over already: the Mouse is in the hole, or both players share a node. So start from those, where the result is known, and ask which positions could have come just before.

Two rules carry a result back by one move. The picture below shows both, on two positions of the fourth example.

<figure data-figure="two-rules"></figure>

So a win passes back at once, but a loss has to wait. We keep a count of open moves for each position. A bad move takes one off the count. When the count reaches zero, every move loses, and the position is lost.

The next picture runs this on the fourth example, one settled position at a time. A queue holds the settled positions, so the earliest settled is looked at first. Watch the start of the chase, row 1 and column 2 of the first grid. A box beside the nodes counts its open moves. It is the last to be settled, because its second move had to be known first.

<figure data-figure="backwards"></figure>

Walking a game backwards from its finished positions like this is called retrograde analysis. The walk itself is a breadth-first search that starts from many positions at once.

### Why the leftovers are draws

In the third example, the queue empties and the start still holds 0. The Mouse steps to node 3. The Cat's only neighbor is the hole, so it has no legal move, and nothing ever settles that position.

The same holds in general. A position left over has no move to a win, or it would be settled. If it has any legal moves, they don't all lose, so at least one leads to another leftover. The player takes that one, and the game goes on until a position repeats. So 0 is the right answer for it.

### The edge that isn't a move

The Cat's count must leave out the hole. The picture below shows one position of the `square-trap` test, where this decides the game.

<figure data-figure="no-hole-for-the-cat"></figure>

If the hole is counted, the count stops at one. The position is never settled, the result never reaches the start, and the code returns 0. The right answer is 1.

### Cost

There are about 2n² positions, and each is looked at once. Looking at one walks the neighbors of one node, at most `n - 1`. That is O(n³) time, about 250,000 steps for 50 nodes. The results, the counts and the queue each hold one entry for a position, so the space is O(n²).
