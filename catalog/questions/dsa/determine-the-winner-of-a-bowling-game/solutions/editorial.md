## Score each player, then compare

The scoring rule is about the past, but it is easy to check too little of that past.

A slow way takes each turn and reads every earlier turn of that player. It looks for a strike, then asks how far back it is. With 1,000 turns that is about 500,000 reads for each player.

**Most of those reads can't matter.** A strike reaches only the next two turns. So a turn needs at most two checks: the turn just before it, and the one before that. That is under 2,000 reads for each player.

The picture below scores five turns of one player, one row for each turn. Watch the two boxes left of "now". The score is doubled exactly when at least one of them is an orange strike.

<figure data-figure="reach"></figure>

Scoring a player is one loop over the turns, adding each score to a total. Run it once for each player, then compare the two totals. In the picture below, a strike two turns back still doubles player 2's last turn.

<figure data-figure="both"></figure>

**Why it is correct.** The rule names exactly two turns that can double a score, and the loop checks both. The code joins them with "or", so two strikes still double the turn only once. The first turn has nothing before it, and the second has only one turn. That is why the code checks `i >= 1` and `i >= 2` before it reads. Each player is scored by a separate run of the loop, so one player's strike can't touch the other's score.

**Checking one turn too few.** A tempting version checks only the turn just before. It agrees with the right answer when the strike is next door. The test `two-turns-back-trap` puts a turn of 0 pins in between.

<figure data-figure="one-back"></figure>

**Ties.** The other slip is in the comparison. A version that returns 1 whenever player 1's total is at least player 2's is wrong when they are equal. On `draw-trap` both players score 3, so the answer is 0, not 1. Test for "higher" both ways, and return 0 when neither holds.

**Cost.** Each player's list is read once, with at most two extra checks a turn. The time is O(n) for `n` turns. We keep only two totals and a position, so the extra space is O(1).
