## Try the jumps in a fixed order, and undo dead ends

A bad jump doesn't look bad when you make it. The knight can jump happily for a long time, and only then find that one square can no longer be reached.

So the plain way is to try a path, and go back when it fails.

Write 1 on the start. From the square the knight stands on, take the first unused square in reach, write the next label, and go on from there. If every square has a label, we have a tour. If no unused square is in reach, this is a dead end. Erase the last label, step back one square, and try its next jump. Undoing a choice on the way back is called backtracking.

The picture below runs this on a board with 3 rows and 3 columns. Watch the middle square: no jump on this board lands there.

<figure data-figure="dead-ends"></figure>

Both paths use eight squares and stop. The start has no other jump, so we know there is no tour. That is why the search can return -1 with confidence: it gives up only after every path has failed.

The erasing matters. A label means "used by this path", not "seen before". If a failed path leaves its labels behind, the next path finds those squares taken.

The trouble is time. A square has up to eight jumps, so the worst case is O(8^(n × m)) paths. On a board of 6 rows and 5 columns, this order writes about 42 million labels before it finds a tour. A better order would meet fewer dead ends.

## Fewest unused moves first, with backtracking

Some squares can't wait. Look at the start of a board with 4 rows and 3 columns, in the picture below. The knight can jump to A or to B.

<figure data-figure="hard-to-reach"></figure>

The knight must enter each square and, unless it is the last one, leave it again. When the knight leaves without taking B, B loses one of its ways in. With one unused neighbour left, B has a way in but no way out.

So before each jump, count the ways on from every square in reach: the unused squares one jump further. Go first to the square with the fewest. This is known as Warnsdorff's rule. A tie goes to the lower row number, then the lower column number.

The picture below runs it on the same board. Watch the steps with two squares in reach.

<figure data-figure="fewest-first"></figure>

It writes 11 labels after the start and erases none. The fixed order writes 61 on this board and erases 50. On 6 rows and 5 columns, 42 million labels become 29.

### Why the undo must stay

The rule is a good guess, not a proof. A count of 1 against 2 is a strong reason. A count of 3 against 4 is only a hint. On the test `six-by-four`, the rule alone gets stuck.

<figure data-figure="rule-alone"></figure>

With the undo kept, the order only decides which jump is tried first. Every jump is still tried if the ones before it fail. So the search finds a tour whenever one exists, and returns -1 only when none does.

### Cost

The worst case is still O(8^(n × m)), since a board with no tour needs every path tried. In practice, most boards of this size with a tour need no undo at all: 8 by 8 writes 63 labels. A few narrow ones need many more. A board with 4 rows and 8 columns takes about 2.7 million. That is well under a second in C++, but about five seconds in Python, past the time limit. The 8 by 4 board is as slow.

Each square visited has at most 8 jumps to count, and each count looks at 8 squares. Space is O(n × m), for the board and for a recursion that is one call deep for each label.
