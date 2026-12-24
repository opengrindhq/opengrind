## Try every number as the target

All the numbers must end at one value, the target, but nobody tells you which. Once a target is fixed, the count is easy. A number `x` needs `|x - target|` moves to reach it, so add those distances up.

Which targets are worth trying? Between two neighbouring values in the list, the total rises or falls at a steady rate. So it is never lower in between than at both ends. One of the listed numbers is always a best target.

The picture below draws the second example as dots and tries each number in turn. The shaded gaps between the dots and the line are the moves.

<figure data-figure="every-line"></figure>

The smallest total is 13, with target 5. This is correct, but `n` targets with `n` distances each take O(n²) time. That is 10 billion distances for 100,000 numbers. It keeps only a few variables, so it is O(1) space.

## Sort, then aim for the middle value

Trying a target tells us more than its own total. It also tells us which way to go next.

Lift the target a little. Every number above it gets nearer, and every other number gets further, all by the same amount. **So only the count on each side matters, not how far off the numbers are.**

The picture below uses the fourth example, `[1, 2, 4, 5, 13]`, whose numbers are already in order. The target climbs from one number to the next. At each step, compare how many numbers are blue (nearer) with how many are orange (further).

<figure data-figure="slide"></figure>

The total falls while the blue numbers are the majority, and rises once the orange ones are. The turn comes at 4, the number in the middle. The average is 5, which costs 16 moves instead of 15. The far-off 13 drags the average up, but on this count it is just one number.

So sort the numbers and take the one at position `n / 2`, rounded down. This middle value is called the median. Then add up the distances to it, as the picture below does on the second example.

<figure data-figure="walk"></figure>

### Why no other target is better

Lift the target above the middle number. That number and all those before it get further away, which is more than half of the list. Lower the target instead, and the middle number and all those after it get further, which is at least half. Either way, the total can't fall.

With an even count there are two middle numbers. Moving between them brings half the list nearer and takes half further, so both give the same total. Either one will do.

The sort is not optional. In `[9, 1, 2, 3, 4]` the middle slot holds 2, which costs 11 moves. The middle number by size is 3, which costs 10.

### Cost

Sorting takes O(n log n) time, and the walks are one more pass. The sorted copy takes O(n) space. The total can reach 10¹⁴, so keep it in a 64-bit integer.
