## Try every way to cut the digits

Squaring is easy. The hard part is that the digits don't say where to cut them.

Start small. A square of one digit has nowhere to cut. A square of two digits can stay whole or be cut once. The picture below checks every number up to 9.

<figure data-figure="every-number"></figure>

Longer squares have more places to cut. The simplest way is to try them all: read each piece as a number, add the pieces, and compare the sum with `i`. The picture below does this for 36, whose square is 1296. The code goes through the same rows in another order and stops at the first match.

<figure data-figure="every-way"></figure>

Two shortcuts would miss 36. Adding up the single digits gives 18. Trying only two pieces gives 297, 108 and 135.

Every extra digit doubles the ways. So a square of `d` digits has 2^(d-1) ways, and each takes about `d` steps to add up. That is O(n · 2^d · d) time and O(d) space. With `n` up to 1000, a square has at most seven digits, so at most 64 ways. That is already quick enough.

## Cut one piece at a time from the left

Many ways begin with the same pieces, and the first approach adds those pieces again each time. It also finishes a sum that is already too big.

So build the ways one piece at a time, and carry a running total. For the next piece, try one digit, then two, and so on. After each piece, what is left is the same question on fewer digits.

**Pieces are never negative, and an extra digit never makes a piece smaller. So once the running total is over `i`, nothing later can bring it back.** Stop there, and don't try a longer piece either.

The picture below runs this search on 36, which passes.

<figure data-figure="search-passes"></figure>

Next is 37, which fails. Watch the red totals: nothing grows under them. The last one rules out two ways at once.

<figure data-figure="search-fails"></figure>

Trying a choice, then going back to try the next one, is called backtracking. Dropping a choice that can't succeed is called pruning.

### Why nothing is missed

Every way to cut has a first piece, and the search tries every length for it. The same holds for each later piece. It drops a choice only when the total is already over `i`, and no way that starts like that can match. It says yes only when every digit is used and the total equals `i`.

Three slips to avoid:

- **Accepting the total too early.** In 37, the pieces 1 and 36 add up to 37, but a 9 is left. The test `sixty` catches this.
- **Stopping when the total equals `i`.** The next pieces may all be 0. For 10, the square 100 cuts into 10 and 0. Stop only when the total is over `i`.
- **Adding a square twice.** For 99, the square 9801 cuts into 98 and 01, and into 98, 0 and 1. Both add up to 99, but 9801 counts once. The test `ninety-nine` catches this.

### Cost

The search reaches each beginning of a way at most once, so a square takes at most about 2^d steps. That is O(n · 2^d) time in the worst case. The calls go at most `d` pieces deep, so the space is O(d).

The saving is modest here. For `n` = 1000, the first approach reads about 149,000 digits, and this one about 42,000.
