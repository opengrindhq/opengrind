## Add up every count from zero

The rules fix every move, so there is nothing to choose. The hard part is how far each move goes. A player stops only when their total beats the other's last move, and that total changes every turn.

The simplest way is to try counts in order. Take one candy from the mover's end and add it up. If that isn't enough, try two candies, then three, each time starting the sum from zero.

The picture below plays `[3, 1, 3, 2, 4, 1, 1, 2]`. Each row of the grid is a size of try, from one candy to three. Each tinted box is one addition. Watch how often the end candies are added again.

<figure data-figure="count-again"></figure>

It is correct, because the first count that beats the last move is the fewest candies that do. But a move of `k` candies needs about `k² / 2` additions.

Suppose the first candy has size 10,000 and the other 99,999 have size 1. Every later move but the last takes more than 10,000 candies, so each needs over 50 million additions. In the worst case this is O(n²) time. It uses O(1) space.

## Take from each end until beaten

Trying one more candy changes the total by only that candy's size. So keep the total you have and add the new candy to it.

Keep three things:

- `lo` and `hi`, the first and last candies still in the row.
- `taken`, the total of this move so far.
- `last`, the total of the move before, which is the one to beat.

The left player takes the candy at `lo` and moves `lo` right. The right player takes the candy at `hi` and moves `hi` left. When `taken` is larger than `last`, the turn ends and `taken` becomes the new `last`.

The picture below plays the same row. Compare the two bars: the move goes on until the lower one is longer, or no candy is left.

<figure data-figure="one-total"></figure>

Each candy is added once, where the first approach added some of them three times. Two positions closing in from opposite ends like this are called two pointers. The game is only played out, step by step, so this is also a simulation.

### Why it's correct

Every size is at least 1, so the total grows with each candy. We compare after every single candy, so the first total that beats `last` uses the fewest candies. Both loops also check that candies are left. That covers the last move, which may run out before it beats anything.

### The trap

A tie doesn't end a move. The loop must go on while `taken <= last`, not `taken < last`. With seven candies of size 2, left takes 2, and right must take two candies, not one. Stopping on ties makes seven moves of one candy each. The right answer is `[4, 8, 6]`.

### Cost

Each pass of the inner loop removes one candy, and no candy comes back. So all the moves together take O(n) time, even with one loop inside another. Only a few numbers are stored, so the space is O(1).
