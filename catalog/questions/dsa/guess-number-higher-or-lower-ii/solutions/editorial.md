## Try every guess, with no memory

Halving a range finds a number in the fewest guesses. Here guesses don't cost the same: a wrong 4 costs four times as much as a wrong 1. We want the least money, not the fewest guesses.

The picture below plays the halving plan on the third example. Watch the last step: the two halves have two numbers each, but the upper one costs far more.

<figure data-figure="halving"></figure>

It also shows how to price a guess. After a wrong guess the number is on one side, and we don't choose which. To be sure of winning, we need money for the dearer side. So guessing `x` costs `x` plus the larger of the two side costs.

Which `x` should go first? We don't know, so try each one and keep the cheapest. Each side is the same question on a smaller range. A range with one number costs nothing, because you know it and your guess is right.

The picture below does this for `n = 3`. Watch the whole range get three prices: 3, 2 and 4.

<figure data-figure="every-guess"></figure>

This is correct, because no first guess is skipped. But the same ranges are worked out again and again. Each extra number makes about three times as many calls. That is O(3ⁿ) time, and O(n) space for the calls waiting on each other. At `n = 40` it would never finish.

## Fill a table over ranges, short to long

What a range costs depends only on its lowest and highest number. How we got there doesn't matter, because the money already paid is the same whatever we guess next. So each range needs working out only once.

Keep the answers in a table, `best[lo][hi]`. For each guess `x` from `lo` to `hi`:

`worst = x + max(best[lo][x - 1], best[x + 1][hi])`

The cell gets the smallest `worst`. An empty side costs 0.

Both sides of a guess are shorter than the range itself. So fill the table by length: first every range of two numbers, then of three, up to the whole range.

The picture below runs this on the second example. Watch the blue and orange cells: they are the two sides, always filled before they are read. The top right cell is the whole range, and it holds the answer.

<figure data-figure="ranges"></figure>

Filling a table of ranges from short to long is called interval dynamic programming. Taking the best choice against the worst reply is called minimax.

### Why it is correct

Some number has to be the first guess, and we price every one. The price uses the dearer side, so it is always enough. Each side's cost is the least for that side, so no plan with that first guess can promise less.

Planning for the cheaper side breaks this. For `n = 3` it guesses 1 and hopes, and returns 1. If the number is 2 or 3, one dollar may not be enough. The answer is 2.

Adding both sides is wrong too, because the number is on only one of them. For `n = 6` that gives 9, but the answer is 8.

### Cost

There are about `n²/2` ranges, and each tries at most `n` guesses. That is O(n³) time, about 1.35 million tries for `n = 200`. The table takes O(n²) space.
