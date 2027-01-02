## Try every ascent count

Ascending every day would climb the most, but you would end far above the start. Every metre up must be paid for with a metre down, and that takes days too.

The order of the days doesn't matter. Only how many of each kind you take does. So try every number of ascending days, from 0 to `days`, and work out the rest:

- The ascents climb `total = ups × up` metres.
- The descents must come to the same total. That only works if `down` divides `total` evenly, and then it takes `total / down` days.
- The ascents and descents together must fit in `days`.

The picture below does this for 11 days, with `up = 9` and `down = 6`. Watch which totals turn green and which are crossed out.

<figure data-figure="every-count"></figure>

Only 0, 2 and 4 ascents work, and the best total is 36 metres. Each count takes constant work, so this is O(n) time for `n` days, and O(1) space. That is fast enough here, but most of the tries were bound to fail. Notice that here an odd number of ascents never balances. That pattern gives a direct answer.

## Repeat the shortest balanced cycle

Ascents can only add up to multiples of `up`, and descents to multiples of `down`. To get back to the start, the two totals must match. So the climb has to be a multiple of both.

The picture below puts the two kinds of total side by side.

<figure data-figure="first-meeting"></figure>

The first match is the least common multiple of `up` and `down`. Here it is 18 metres: 2 ascents and 3 descents. Call those 5 days a block. Every trip back to the start climbs a whole number of 18s, so it takes as many days as that many blocks.

To find the block directly, use `g`, the greatest common divisor. It is the longest piece that fits evenly into both distances, 3 metres here. An ascent is then `up / g` pieces long and a descent is `down / g`. Swap the two numbers to balance them: take `down / g` ascents and `up / g` descents. Both sides come to the same length. The two numbers share no factor any more, so nothing smaller balances.

Then count how many whole blocks fit in `days`. The picture below works out each number in turn.

<figure data-figure="fit-blocks"></figure>

### Why it can't be beaten

A trip that climbs `k` blocks' worth of metres needs `k` blocks' worth of days, in whatever order you take them. So the most blocks that fit gives the largest climb. Days left over are too few for another block, so you stay put on them.

### The traps

Don't pair one ascent with one descent. The metres have to match, not the days. With 4 days, `up = 3` and `down = 2`, pairing says 6. The shortest block takes 5 days, so the answer is 0.

Don't skip the division by `g`. With 7 days, `up = 4` and `down = 6`, a block of 6 ascents and 4 descents takes 10 days and doesn't fit. The real block is 3 ascents and 2 descents, which climbs 12 in 5 days.

Round the number of blocks down before you multiply. Part of a block leaves you above the start.

### Cost

Finding `g` with Euclid's algorithm, which repeats a remainder, takes O(log(up + down)) time. Everything after it is a few sums, however many days there are. Space is O(1).
