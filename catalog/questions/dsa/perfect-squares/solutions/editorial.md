## Try each square and recurse

The hard part is that the biggest square isn't always the right one to take. For 12, taking 9 first leaves 3, and that needs three more 1s. That makes four squares, but 4 + 4 + 4 needs only three.

So we try every square that fits. Once a square is taken away, the same question remains for a smaller total. The answer is one square plus the fewest squares for what is left. We keep the smallest count over all the squares. A total of 0 needs no squares, so the recursion stops there.

Step through the picture, which makes 5. The purple box is the total being worked on, and the blue one is what is left. Watch for the two orange boxes. Both ask how to make 1, and the second is worked out from scratch.

<figure data-figure="tries"></figure>

This is correct, because every sum of squares is tried. But the repeats grow fast. For 5 there are 9 calls, for 12 there are 104, and for 50 there are about 60 million.

Each call tries up to `sqrt(n)` squares, and the calls go up to `n` deep. So time is at most O(sqrt(n)^n), and space is O(n) for the call stack.

## Build answers from 1 up to n

The fewest squares for a total doesn't depend on how we got to that total. So each total needs working out only once.

Every total also depends only on smaller totals, because every square is at least 1. So we can keep one box per total and fill them from left to right. For each total, look back one square, for every square that fits. Take the smallest box found and add one.

Step through the picture, which goes up to 12. Each arrow comes from one square back. The box being filled is purple, and the smallest boxes it looks back at are blue. In the last step, watch which box wins. Taking away 9 leads to a box that says 3, but taking away 4 leads to one that says 2.

<figure data-figure="boxes"></figure>

Filling in small answers first and reusing them is called dynamic programming, and the row of boxes is its table.

### Why nothing is missed

Any best sum for a total has a last square. Take that square away, and the rest must be a best sum for what is left, or we could swap in a better one. We try every possible last square, so we try the right one. Each arrow starts at a box that is already final.

Two near-misses look reasonable. The first always takes the biggest square. On `n = 18` it takes 16, 1 and 1, which is three squares, but 9 + 9 is two.

The second uses only squares smaller than `n`. On `n = 4` it returns 4, for four 1s. The answer is 1, because 4 is itself a square.

### Cost

There are `n` totals, and each tries at most `sqrt(n)` squares. That is O(n sqrt(n)) time. For `n = 10,000` it is about 660,000 lookups. The boxes take O(n) space.
