## Search every line of play

A big number at an end is tempting. But taking an end opens up the number behind it, and the other player moves next.

The picture below shows it on the last example, `[4, 12, 5, 3]`. Both players always take the larger end. Watch who gets the 12.

<figure data-figure="larger-end"></figure>

So a turn can't be judged by the number it takes. We have to look at what it leaves.

Two scores are a lot to follow, so keep one number instead: the **lead**. That is how many more points the player to move ends with than the other player, counting only the numbers still in the row.

Suppose you take a 3, and on what is left the other player can lead by 2. You finish 3 − 2 = 1 ahead. That works for any turn:

`my lead = the number I take − the other player's best lead on the rest`

If their best lead is below zero, they end behind on the rest. Subtracting it then adds to yours.

There are only two ends to take, so try both and keep the larger lead. The picture below does this for every row the game can reach. Boxes lower down are answered first. Watch for the two boxes tinted alike.

<figure data-figure="every-game"></figure>

The first player wins when the lead on the whole row is zero or more. This is correct, because every line of play is a path down the tree. The other player's best reply is counted too, since each box holds the best for whoever moves there.

But each extra number doubles the work. For 20 numbers that is over a million calls. The time is O(2^n), and the space is O(n) for the calls waiting on each other.

## A table over every stretch

The middle pair, 12 and 5, was worked out twice. Its lead was the same both times, because only the numbers left matter, not how we got there.

What is left is always one unbroken stretch of the row, since numbers go only from the ends. For 20 numbers there are just 210 stretches. So work out each stretch's lead once, and write it down.

Both leads that a stretch needs are for stretches one number shorter. So start with single numbers, whose lead is the number itself. Then do every stretch of two, then three, up to the whole row.

In the picture below, each cell is one stretch. Its row gives the first number and its column the last. Taking the left end leads to the blue cell, and taking the right end to the orange one.

<figure data-figure="leads"></figure>

The top right cell says 6. The first player can win 15 to 9.

This is dynamic programming on a game: store the best lead for each position, and subtract the other player's. Because each position is a stretch of the row, it is also called interval DP.

### One row is enough

The code doesn't keep the whole grid. A stretch only reads leads of the length just before it, so `best[left]` holds the lead of the stretch that starts at `left`, for the current length.

Go from left to right. Before the write, `best[left]` is still the stretch without its right end. `best[left + 1]` is the stretch without its left end. Going from right to left would overwrite `best[left + 1]` too early. On `[1, 1, 5, 2, 1]` that mistake returns `true`, but the answer is `false`.

### Ties

A tie counts as a win for the first player, so the last test is `>= 0`. With `> 0`, the row `[4, 4]` returns `false`, but the answer is `true`.

### Cost

There are about n²/2 stretches, and each takes one comparison. That is O(n²) time. One row of n leads is O(n) space.
