## Try every order of moves

Every order of moves ends with the same single pile, but the bills differ. A stone is paid for again each time its pile is merged. So what we merge early matters, and we can't see the effect until later.

First, can the row reach one pile at all? A move turns `k` piles into one, so it takes away `k - 1` piles. We start with `n` and want 1. So `n - 1` must divide evenly by `k - 1`. If it doesn't, return -1.

If it does, the simplest way is to try everything. Pick any `k` neighbours as the first move, pay for it, and solve the shorter row the same way. Keep the cheapest.

The picture below does this for the fourth example: piles of 9, 5, 6, 7 and 8, three at a time. Watch what the last move pays in each order.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But the number of orders explodes. Ten piles merged in pairs have 9 × 8 × … × 1 orders, which is 362,880, and we can be given 30 piles. At worst that is O(n!) time. The space is O(n²), for the rows waiting on the way down.

## Solve every stretch of piles

It is tempting to skip the search and always make the cheapest move. The picture below tries that on piles of 3, 3, 2 and 4, merged in pairs. The answer there is 24.

<figure data-figure="cheapest-first"></figure>

So we do need to compare choices, but not whole orders. Look at the end instead of the start. The last move always pays for every stone in the row. What came before it falls into two parts that never touch each other. The picture below shows where the row can be split.

<figure data-figure="last-move"></figure>

So the cost of a row is the cost of its left part, plus the cost of its right part, plus all its stones. Each part is a shorter stretch of neighbouring piles, and we can ask the same question about it.

Some stretches can't become one pile. With `k = 3`, four piles stop at two. For those we store the cost of merging as far as they go. They are split the same way, but there is no last move, so we don't add their stones.

A stretch is fixed by its first and last pile, so a table with a cell for each pair holds them all. Fill in the short stretches first. The picture below does it for the fourth example. Watch the blue and orange cells: they are always filled before they are needed.

<figure data-figure="stretches"></figure>

The stones in a stretch come from prefix sums. These are running totals from the left, so one subtraction gives the total of any stretch. Filling a table of stretches from short to long is called interval dynamic programming.

### Why it is correct

The first pile of the final `k` was made from some piles at the left end of the stretch. Its length must be 1, or 1 plus some number of `k - 1`s, and we try every one. The right part then ends as exactly the other `k - 1` piles. The two parts share no move, so the cheapest way to do both is the cheapest way to do each.

The left part has to end as one pile. If we split everywhere, two piles and two piles look free, as if four piles could stop at two without a move. On the fourth example that mistake returns 35, not 53.

### Cost

There are about `n²/2` stretches, and each tries at most `n` splits. That is O(n³) time, and a larger `k` means fewer splits. For 30 piles it is a few thousand additions. The table takes O(n²) space.
