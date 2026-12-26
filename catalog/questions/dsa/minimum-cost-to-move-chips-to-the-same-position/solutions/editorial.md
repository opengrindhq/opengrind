## Try every chip as the meeting position

The chips can meet anywhere on the line, and we aren't told where. Let's pick one place first and work out what it costs.

A chip gets most of the way there with free moves of 2. If the distance is even, those moves cover all of it, and the chip pays 0. If the distance is odd, one step of 1 is left over, and the chip pays 1. No chip ever pays more than that, however far away it is.

So try each chip's own position as the meeting place. Add up what every chip pays, and keep the smallest total. The picture below does this for `position = [8, 3, 5]`, one chip at a time.

<figure data-figure="every-target"></figure>

Is it enough to try only positions that hold a chip? If an even position is best and some chip is even, meeting at that chip costs the same. If no chip is even, every chip pays 1 to get to an even position. Meeting at any chip is then cheaper, because it costs 0. The same holds for odd positions.

With `n` chips there are `n` places to price, and each looks at `n` chips. That is O(n²) time and O(1) space. It passes for 100 chips, but look at the rows for 3 and 5: they are the same. We priced the same thing twice.

## Count odd and even positions

Those two rows match because 3 and 5 are both odd. A free move of 2 never changes whether a position is odd or even. The picture below puts the odd positions in one row and the even ones in another, with the chips of the first example shaded.

<figure data-figure="two-rows"></figure>

Free moves run along a row, so each row's chips gather for nothing. Only changing rows costs anything, and it costs 1 per chip. The exact positions no longer matter, only how many chips each row holds.

That leaves two choices. The odd chips move to the even row, or the even chips move to the odd row. The smaller group should move, so the answer is the smaller count. In the picture below, watch what each chip does to the odd count, and which group moves at the end.

<figure data-figure="count-rows"></figure>

### Why it's correct

Wherever the chips meet, that place is odd or even. If it is even, every odd chip needs at least one paid step, because free moves can't change its row. One is also enough. So an even meeting place costs exactly the number of odd chips, and an odd one costs exactly the number of even chips. There is no third kind of place.

Whether a number is odd or even is called its parity. This argument rests on parity being an invariant of the free move, something the move never changes.

Two shortcuts fail:

- **Meeting at the first chip.** On `[1, 2, 4, 6]` the first chip is the only odd one. Meeting there costs 3, but the answer is 1.
- **Adding up distances to the middle chip.** On `[1, 5]` that gives 4, but two free moves make the answer 0.

### Cost

One pass looks at each chip once, so this is O(n) time. It keeps two counts, so it is O(1) space. Large positions cost nothing extra, because only odd or even is checked.
