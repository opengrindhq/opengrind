## Try both ends at every turn

You score the stones that stay, not the one you take. So taking the smaller end looks right, since more stays to score.

The picture below plays the last example, `[3, 1, 6, 5]`, with both players always taking the smaller end. Watch who gets to take the 1.

<figure data-figure="smaller-end"></figure>

Alice finished 7 ahead, but she could have finished 9 ahead. Her first turn scored the most and still cost her 2. So a turn is worth its points minus what the other player can do next.

Two scores are a lot to follow, so keep one number instead: the **gap**. That is how many more points the player to move will score than the other player, from here to the end.

Suppose your turn scores 10, and on what stays the other player's best gap is 1. You finish 10 − 1 = 9 ahead. That works for any turn:

`my gap = the total of what stays − the other player's best gap on it`

Alice wants a large gap and Bob a small one, so each simply wants the largest gap on their own turn. There are only two ends to take. Try both and keep the larger gap.

The picture below does this for every row the game can reach. Lower boxes are answered first. Watch for the two boxes tinted alike.

<figure data-figure="every-game"></figure>

This is correct, because every line of play is a path down the tree. The other player's best reply is counted too, since each box holds the best gap for whoever moves there.

But each extra stone doubles the work. For 20 stones that is about a million calls. The time is O(2^n), and the space is O(n) for the calls waiting on each other.

## Fill a table of gaps, shortest rows first

The middle pair, 1 and 6, was worked out twice, with the same gap both times. Only the stones left matter, not how the game got there.

Stones go only from the ends, so what is left is always one unbroken stretch of the row. A row of 20 stones has just 210 stretches. So work out each stretch's gap once, and write it down.

Each stretch also needs the total of what stays after a turn. Adding those stones up each time would be slow. The picture below prepares every total in one walk.

<figure data-figure="totals"></figure>

These running totals are called prefix sums. The total of a stretch is the total up to its last stone, minus the total before its first.

Now fill in the gaps. A stretch needs the gaps of the two stretches one stone shorter. So start with single stones, whose gap is 0, then do every stretch of two, then three, up to the whole row.

In the picture below, each cell is one stretch. Taking its left end leads to the blue cell, and taking its right end to the orange one.

<figure data-figure="gaps"></figure>

The top right cell says 9. Filling answers for stretches from short to long is called interval dynamic programming.

### One row is enough

The code doesn't keep the whole grid. A stretch only reads gaps of the length just before it. So `gap[i]` holds the gap of the stretch that starts at `i`, for the last length filled, and `filled` collects the next length.

### Where it goes wrong

A single stone has a gap of 0, not its own value, because nothing stays to be scored. Starting from the stones' values returns 0 on `[3, 9]`, but the answer is 9.

The other player's gap is subtracted, never added. Adding it on `[4, 1, 6, 2]` returns 24, but the answer is 10.

### Cost

There are about n²/2 stretches, and each takes a few subtractions. That is O(n²) time. For 1,000 stones it is about 500,000 stretches, which is quick. The prefix sums and one row of gaps take O(n) space.
