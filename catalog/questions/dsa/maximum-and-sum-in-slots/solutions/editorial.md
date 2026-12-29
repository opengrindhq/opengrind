## Try every placement

Every number would like the slot where it scores most. But a slot has only two places, so the numbers compete. One of them may have to take a worse slot, and it isn't clear which.

The picture below lets each number take its best free slot. The 7 grabs the last place in slot 2, and the 2 is left with nothing.

<figure data-figure="best-slot-now"></figure>

The 7 should have given way. It loses only 1 point by moving to slot 1, and the 2 loses both of its points. But we learned that only when the 2 arrived.

So start with the simplest way that is always right: try everything. Each number tries every slot with a free place, then the next number does the same. Keep the best total.

<figure data-figure="every-placement"></figure>

No placement is skipped, so the answer is correct. But 18 numbers in 9 slots can be placed in more than 12 trillion ways. With `s` slots and `n` numbers, the time is at most O(sⁿ). The space is O(n + s), for the calls and the counts.

## Table of how full each slot is

Look at the two orange boxes in the tree. The numbers inside the slots have swapped, but the choices below are the same.

<figure data-figure="same-room"></figure>

The numbers still to come don't care which numbers are already placed. They only care how many places are left in each slot. **So for each way to fill the slots, one number is enough: the best score so far.**

A slot holds 0, 1 or 2 numbers. Nine slots can be filled in 3⁹ = 19,683 ways, which is a small table.

Now place the numbers one at a time. Take every filling reached so far, and try the number in each slot with a free place. The new score is the old one plus the number AND the slot. It goes in the new filling's box, if it beats the score already there.

With two slots the table is a small square. In the picture below, watch the middle box. Two placements meet there, and only the better one stays.

<figure data-figure="one-box-per-filling"></figure>

The answer is the largest box at the end. It isn't always the box for full slots, because there may be fewer numbers than places. This method is called dynamic programming.

### Storing a filling as one number

Write how many numbers each slot holds as one digit: 0, 1 or 2. Read the digits as a number in base 3. Slot 1 is worth 1, slot 2 is worth 3, slot 3 is worth 9, and so on.

If slot 1 is full and slot 3 holds one number, the filling is 2 × 1 + 0 × 3 + 1 × 9 = 11. Placing a number in slot 2 adds 3. This is a bitmask with three values for each slot instead of two.

### Why each number gets a fresh table

The code reads one table and writes another. With a single table, a box written by a number could be read again for the same number. That number would then be placed twice. On the test `one-number`, the only 7 would be counted two times, and the result would be 2 instead of 1.

### Why nothing is missed

Take the best placement and follow it number by number. At each point it has some filling, and our box for that filling holds at least its score. The rest of the placement works from our box too. So the last box can't end up lower.

### Cost

For each of the `n` numbers, we go through up to 3ˢ fillings and try `s` slots. That is O(n · 3ˢ · s) time. At the limits it is about 3 million steps. The two tables take O(3ˢ) space.
