## Rebuild each piece and measure it

A piece can start anywhere and end anywhere after that, so there are many of them. Each one has its own largest and smallest value.

The simplest way is to build every piece in turn. Find its largest and smallest values, and add the difference to a total.

This is correct, but it reads the same values again and again. A list of 1,000 values has about 500,000 pieces, and they are 334 values long on average. That is about 167 million values to read: O(n³) time. Each piece is copied out, so it takes O(n) space.

## Grow each piece and keep its extremes

A piece and the next longer one differ by a single value. So fix the start and grow the piece to the right. The new value can only replace the largest or the smallest so far, and two comparisons settle that.

The picture below does this on the first example. Its grid has one cell for every piece, and each step fills one.

<figure data-figure="every-piece"></figure>

The smallest value must move as well as the largest. On `nums = [5, 1]`, keeping the first value as the smallest gives a gap of 0. The answer is 4.

Each piece now takes constant work, so this is O(n²) time and O(1) space. With at most 1,000 values that is fast enough. But it still visits every piece one by one.

## Sum the largest and smallest values by how far they lead

Each gap is a largest value minus a smallest one. So the total is the sum of all the largest values, minus the sum of all the smallest values. We can work out the two sums apart.

Now turn the question round. **Don't ask which value is the largest of a piece. Ask how many pieces a value is the largest of.** Then the value times that count adds all those pieces at once.

A value stays the largest until the piece reaches a bigger one. Count the starts it allows on its left and the ends it allows on its right. Any such start goes with any such end, so the pieces number `left × right`. In the grid they form a solid block, as the picture below shows.

<figure data-figure="owners"></figure>

The smallest values need no new code. Flip every sign, and the smallest value becomes the largest. The sum on the negated list comes out with its sign already flipped, so we add it.

### Finding the reach with a stack

To fill `left`, we need the nearest bigger value before each value. Looking back one by one could cost O(n) each time.

But some values can be forgotten. Once a bigger value arrives, a smaller one before it can't stop anyone later: the bigger value stands in between. So keep only the values that can still stop a later one. They get smaller towards the newest, so the ones to drop are always on top. This is called a monotonic stack.

<figure data-figure="reach-left"></figure>

The same scan from the other end fills `right`.

<figure data-figure="reach-right"></figure>

### Why every piece counts once

The largest value of a piece can reach both of its ends, so it counts that piece. Every smaller value in the piece is stopped before one of the ends. So with no equal values, each piece has exactly one owner.

Equal values need a rule. The near-miss below lets a value reach past its equals on both sides. Watch the whole list, `[-7, 0, -7]`, get claimed twice.

<figure data-figure="tied-claims"></figure>

So an equal value must stop the reach on one side only. Our left scan drops only smaller values, so an equal value stops it. The right scan drops equal values too, and reaches past them. A shared piece then goes to the leftmost copy alone.

### Cost

Each scan puts every value on the stack once and drops it at most once. There are two scans for each of the two lists, so this is O(n) time. The stack, the counts and the negated list take O(n) space.
