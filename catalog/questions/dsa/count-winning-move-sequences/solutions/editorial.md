## Try every play

Scoring one play of Bob's is easy. The hard part is how many plays there are.

Bob has three choices in round 1. After that he has two, because he can't repeat himself. So play the game out: in each round, try every move he may make, and carry his lead along. His lead is his points minus Alice's. After the last round, a lead above 0 counts as one win.

The picture below does this for the second example, `s = "FE"`. Watch the bottom row: each box there is one whole play.

<figure data-figure="all-plays"></figure>

It is correct, because every allowed play gets its own bottom box. But `n` rounds make 3 × 2ⁿ⁻¹ plays, and each extra round doubles that. At 40 rounds it is already more than a trillion. That is O(2ⁿ) time, and O(n) space for the calls in progress.

## Count sequences by lead

Trying every play treats each one as different. Often they aren't. The picture below takes two of Bob's plays from the third example, `s = "FFEW"`.

<figure data-figure="same-spot"></figure>

What can happen from here on depends on only two things: Bob's last move, which limits his next one, and his lead. Once two plays agree on both, every way to finish one also finishes the other, with the same result. So we don't need the plays. We need only **how many** plays there are for each last move and lead.

Keep those counts in a small table: one line for each last move, one column for each lead. To fill the line for a new move `b`:

- Bob's move before it was one of the other two. Add those two lines, column by column.
- If `b` beats Alice's move, the lead grows by 1, so write the sum one column to the right. If it loses, write it one column to the left. On a draw, leave it in place.

The picture below runs this on `"FFEW"`. Watch round 3, where the two plays above meet: the line for F gets a 2 at lead 1.

<figure data-figure="lead-rows"></figure>

At the end, add up every count with a lead above 0. Building each answer from a table of smaller, finished counts is called dynamic programming.

### Why it's correct

Every play has exactly one last move and one lead, so it is counted in exactly one box. Its move before the last is one of the other two, so it is added exactly once. Nothing is missed or counted twice.

The line for `b` must never feed itself. On `s = "WW"`, allowing repeats gives 3, but the answer is 2: after winning with E, Bob can't play E again.

### The size of the numbers

Leads run from `-n` to `n`. An index can't be negative, so the code shifts every lead by `n`: lead 0 sits at column `n`.

The counts roughly double each round, so reduce them modulo `10^9 + 7` as you add. With 40 rounds of `W`, the full count is far above that limit.

### Cost

Each round fills 3 lines of `2n + 1` columns. Each box takes constant work, so `n` rounds take O(n²) time. Only the counts before and after the current round are kept, so space is O(n).
