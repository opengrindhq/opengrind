## Pattern

Simulate with prefix sums first. Then see that the values count routes through a grid, and work out only the one you need.

## Key insight

Each new value is the one on its left plus its own old one. That is also how routes through a grid add up, so the last cell counts routes: `n - 1 + k` moves, `k` of them down.

## Questions that lead there

1. Show `question`. What will the three cells hold after the second second?
2. To get the last cell, do you need to add up the whole row again? Show `seconds`, then step through it.
3. In that picture, which two cells does each new value come from?
4. How many additions is that when `n` and `k` are both 1,000? Is it fast enough?
5. Suppose you walk this grid moving only right or down. How many ways are there into a cell, given the ways into the cell above and the cell on its left? Show `routes`.
6. What do all the routes to the last cell have in common, and what differs?
7. One more second is one more move down. Where can it go in a route, and how many times does each longer route get made? Show `new-down`.
8. So how do you get from one second's last cell to the next without the others? Show `last-column`, then step through it.
9. We keep only remainders. What goes wrong if you divide one?

## Traps

- **Summing cells already replaced this second.** Ask: "When you reach the third cell, what do the two before it hold?" Let them run `example-1`, where it gives 8 instead of 6.
- **Dividing after taking the remainder.** Small answers hide it. Let them run `equal-sides`.
- **One move too many.** A route starts in cell 0, so it makes one move right fewer than there are cells. Let them run `one-cell-one-second`: counting one move too many gives 2, but the answer is 1.
- **No remainder until the end.** In a language with fixed-size integers the values overflow. Let them run `modulus-hit`.

## Prerequisites

- Loops over an array and a running total.
- What a remainder is, and that you can take it after every addition or multiplication.
- For the faster way: that dividing is different once only the remainder is kept.
