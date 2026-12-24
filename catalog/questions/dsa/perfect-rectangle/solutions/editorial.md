## Check every pair for overlap

A fill can go wrong in two ways: a gap, or a place covered twice. Adding up areas is a quick first test. The total must equal the area of the smallest box around all the pieces.

That test is not enough. An overlap adds area and a gap takes it away, so the two can cancel. The picture below shows the third example, where that happens.

<figure data-figure="same-area"></figure>

So check the overlaps as well. Two pieces are apart when an upright or level line has one on each side. Touching along that line is fine. The picture below checks every pair of the first example.

<figure data-figure="every-pair"></figure>

Both checks together are enough. If nothing is covered twice and the total area equals the box, no space is left for a gap.

With `n` pieces there are about n²/2 pairs, which is 200 million for 20,000 pieces. That is O(n²) time and O(1) extra space, which is too slow. We need to catch an overlap without comparing pieces.

## Toggle the corners in a set

Look at the points where pieces have their corners, and count the corners that meet there. The picture below does it for the first example. At each dot, count the pieces that have a corner there.

<figure data-figure="corners-meet"></figure>

In an exact fill, corners meet in twos or fours everywhere except at the box's own four corners. So we don't need the count, only whether it is odd or even. Keep a set of points and toggle each piece's four corners: add a point that is absent, remove one that is there. Points with an even count drop out.

The picture below runs this on the first example. At the end, only the box's four corners should be in the set.

<figure data-figure="toggle"></figure>

Take away the last piece, as the second example does, and nothing cancels the corners around the hole. Eight points stay in the set, so the answer is false.

### Why the area still matters

The set only knows odd from even, so a piece laid exactly on top of itself disappears from it. The picture below shows the test `square-under-square`. The corners look perfect, but the area is too big.

<figure data-figure="twice"></figure>

### Why the two checks are enough

Suppose only the box's four corners are left. Take any point and the four small squares that meet there. A piece covers one of them if its corner is at the point, and none, two or all four if not.

So where an even number of corners meet, the four squares are covered an even number of times in total. Start at a corner of the box, where the square inside is covered an odd number of times and the three outside are not covered. Move along to the next point. Three of its squares are known by now, so the fourth must be odd too. This carries on through the whole box.

An odd number is never zero, so there is no gap. If the areas also match, no square can be covered more than once. The fill is exact.

### Cost

Each piece costs four set operations, so the time is O(n) on average with a hash set. The C++ code uses an ordered set, which makes it O(n log n). The set can hold up to four points for each piece, so the space is O(n).
