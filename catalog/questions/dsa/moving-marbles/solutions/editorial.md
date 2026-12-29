## Move each marble at every step

A move names a position, not a marble. So we don't know which marbles it moves, or how many.

The simplest way is to keep one entry per marble, holding its position. For each move, go through all the marbles. Every marble on the source now gets the target. At the end, keep each position once and sort.

The picture below runs four moves on six marbles. Orange marbles are the ones a move changes. Watch how many blue ones are read for nothing.

<figure data-figure="every-marble"></figure>

This is correct, because it does exactly what the moves say. The slow part is finding the marbles. With `n` marbles and `m` moves it takes O(n × m) time. With 100,000 of each, that is 10 billion reads. It stores one entry per marble, so O(n) space.

## Track occupied positions in a set

The answer asks which positions hold a marble. It never asks how many, or which ones. So we can forget the marbles and remember only the occupied positions.

**What does one move change?** All the marbles leave the source together, so the source is empty. They land on the target, so the target is occupied. Every other position stays as it was.

A set is a collection that keeps each value once, and adds or removes a value in about constant time. Keep the occupied positions in one. For each move, remove the source and add the target.

The picture below runs the same four moves. Each one touches two positions at most, however many marbles there are.

<figure data-figure="two-changes"></figure>

### Why it is correct

At the start the set holds exactly the occupied positions. Each move updates the only two that can change, so the set is still exact after it. After the last move it holds the answer, which we sort.

The moves must be taken in order. A tempting shortcut keeps the starting positions that are never a source, then adds every target. It forgets that a pile can move again. In the test `trap-chain`, one marble goes from 1 to 2, then from 2 to 5. The shortcut returns `[2, 5]`, but only 5 is occupied.

The order inside a move matters too: remove, then add. When a move ends where it starts, adding first and removing second loses the position. In the test `stay-put`, the move from 7 to 7 would lose 7.

### Cost

Building the set takes `n` steps, and each of the `m` moves takes constant time on average. A move never makes the set larger, so at most `n` positions are left to sort. That is O(n + m + n log n) time and O(n) space.

The Java code uses a `TreeSet`, a set that stays in order. It needs no sort at the end, but each change costs O(log n).
