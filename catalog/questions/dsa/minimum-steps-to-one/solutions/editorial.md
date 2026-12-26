At each number you may have up to three moves, and the one that shrinks the number most isn't always the best. So we need a way to compare moves without guessing.

## Try every move

Suppose we knew the fewest moves for every number one move away. We would step to the one with the smallest count, and add 1 for that move.

So ask the same question again for each number a move leads to. This stops at 1, which needs 0 moves.

The picture below runs it on 7. Watch the small numbers near the bottom.

<figure data-figure="every-move"></figure>

This is correct, because every allowed move is tried at every number. But 2 is solved four times just to answer 7, and the repeats pile up quickly. For `n = 100` the function is called 58,140 times.

### Cost

Each call makes at most three more, and the calls go at most `n` deep. So the time is at most O(3^n). The true count grows more slowly than that, but still faster than any fixed power of `n`. The calls waiting to finish take O(n) space.

## Fill a table from 1 up

The fewest moves from 2 never change, however we arrived at 2. So solve each number once and write its count down.

**Every move leads to a smaller number.** So if we go up from 1, each count we need is already written.

Keep a table with one box for each number. Box 1 says 0. For each number after it, look at the boxes its allowed moves reach, take the smallest count, and add 1.

The picture below fills the boxes up to 10. Watch the last step, where the two moves disagree.

<figure data-figure="boxes"></figure>

Filling a table of small answers in order, so bigger ones can read them, is called bottom-up dynamic programming.

### Why it is correct

The first move from a number must be one of the allowed ones. After it, the best we can do is the count in the box it reaches. We compare all of those boxes, so no shorter way is missed. The boxes we read are smaller numbers, filled earlier, so their counts are final.

### Why not always halve?

Halving looks like the fastest way down. The picture below follows that rule from 10, over the boxes we just filled.

<figure data-figure="halving-first"></figure>

The rule sees that 5 is smaller than 9. It doesn't see that 5 needs more moves. The test `halve-first-trap` starts from 20 and catches it too: the rule takes five moves, and four are enough.

Trying to divide by 3 first doesn't help. From 10 that rule can't divide by 3, so it halves and makes the same mistake.

### Two more slips

Check the remainder before dividing. Without the check, 5 "halves" to 2 and seems to need two moves, but `typical-five` expects 3.

Keep all three moves. Without the divide by 3, 9 takes four moves instead of two, and `no-thirds-trap` fails.

If `n` is 1, the loop never runs and the answer is the 0 in box 1.

### Cost

Each of the `n` boxes is filled once, from at most three others. That is O(n) time. The table holds a count for every number up to `n`, so it takes O(n) space.
