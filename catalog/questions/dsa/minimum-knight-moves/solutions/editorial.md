## Grow outward in whole rounds

A knight can't step straight to the square beside it. To reach `(1, 0)` it must jump away and come back, and that takes 3 moves. So how far a square is tells us little about how many moves it takes.

The simplest way is to try every sequence of jumps: all of length 1, then all of length 2, and so on. The first length that ends on the target is the answer. But there are 8 sequences of one jump, 64 of two and 512 of three. Some targets need 150 jumps.

Most of those sequences end on squares we have already been to. Suppose a square was first reached in 2 moves. Going on from a later visit to it can't be better. So each square needs only one visit, the earliest.

That gives us rounds. Round 1 holds every square one jump from the origin. Round 2 holds every new square one jump from round 1. A square that is new in a round could not be reached in fewer moves, or an earlier round would hold it. So the first round that holds the target is the answer.

One more saving. The board looks the same to the left and right, and up and down. So `(-1, 2)` takes as many moves as `(1, 2)`, and we can take absolute values and keep one quarter of the board.

The picture below runs this on the second example. Watch the target, `(1, 0)`. It stays blank while squares much further away are reached.

<figure data-figure="rounds"></figure>

### Cost

If the answer is `m` moves, the rounds reach a number of squares that grows with m². So both time and space are O(m²). The rounds spread in every direction, even away from the target. For `(300, 0)` they reach 78,826 squares, and that is after folding.

## Breadth-first search inside a box

A good route has no reason to wander far from the origin and the target. So search only a box around the two. On an endless board, the box is also a clear bound on the work.

We can also drop the separate rounds. Write on each square its number of moves. Keep a queue, a line where squares join at the back and leave from the front. It starts with the origin, numbered 0. Take the front square off and try its eight jumps. Each blank square in the box gets one more and joins the back. This order is called breadth-first search.

The picture below runs it on the first example, the target `(2, 1)`. Watch where the squares numbered 2 join.

<figure data-figure="one-square"></figure>

All squares numbered 1 leave the queue before any numbered 2, and so on. These are the same rounds as before, one square at a time. So the first number a square gets is its fewest moves.

### How much room does the box need?

The box can't fit the origin and the target tightly, because a short route may swing past them. The picture below shows the second example again, with only one square of room.

<figure data-figure="narrow-box"></figure>

It returns 5, and the answer is 3. Test `step-over` catches the same mistake. For every target within the limits, two squares of room are enough. The code keeps four, to be safe.

### The tempting shortcut

A jump gains up to two squares along one axis. So it is tempting to halve the longer distance and round up. That fails on test `diagonal-run`, the target `(2, 2)`. The shortcut says 1, but the answer is 4. A jump that gains two squares on one axis gains at most one on the other.

### Cost

Call the sides of the box `w` and `h`. Each square joins the queue at most once and tries eight jumps, so the time is O(w × h). The numbers and the queue take O(w × h) space. For `(300, 0)` the box has 2,781 squares. Within the limits it never has more than 25,281.
