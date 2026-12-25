## Sort, then pick the ends

One choice of four positions settles two products at once. We want the first product large and the second one small.

We could try every choice of four positions. But there are about n⁴ of them, far too many for 10,000 values. So look at what makes one choice better than another.

Start from any two pairs and look for a trade that helps. There are two kinds:

- **Between the pairs.** The second pair holds a larger value than one in the first pair. Trade them. The first product grows and the second falls.
- **With an unused value.** An unused value is larger than one in the first pair, or smaller than one in the second. Trade them. One product improves and the other stays.

Every value is positive, so these trades always widen the gap. The picture below makes one trade of each kind on the first example. Watch the gap at the end of each row.

<figure data-figure="trade-up"></figure>

When no trade helps, the first pair holds the two largest values. The second holds the two smallest. Any choice can be traded to this one without losing anything, so nothing beats it.

Sort a copy of the list. The first pair is its last two values, and the second pair is its first two. With at least four values, the two ends never share a position.

### Cost

Sorting takes O(n log n) time. The sorted copy takes O(n) space.

## Track the extremes in one pass

Sorting puts every value in order, but we read only four of them. One pass can find those four.

Keep two slots for the big pair, `big1` and `big2`, and two for the small pair, `small1` and `small2`. Here `big2` is the lower of the big pair, and `small2` is the higher of the small pair. Those two decide who gets in:

- **Above `big2`.** The value joins the big pair, and the old `big2` leaves.
- **Below `small2`.** The value joins the small pair, and the old `small2` leaves.

Make both checks for every value, because the first few values can belong to both pairs. By the end there are at least four values, so four different positions can fill the slots.

The picture below reads the fourth example. The blue line is drawn at `big2` and the orange line at `small2`. Watch what happens to the 4, which lands between them.

<figure data-figure="four-slots"></figure>

### Why nothing is lost

When the 4 is skipped, two larger values and two smaller ones are already held. The blue line never goes down and the orange line never goes up. So a value left out of a pair can never be needed there again.

### The near-misses

- **Taking the small pair from the front.** On `[9, 2, 8, 1, 7]`, the first two entries are 9 and 2. Using them gives 72 - 18 = 54, but the answer is 70. The small values can sit anywhere.
- **Removing repeated values.** On `[4, 4, 1, 2]`, the big pair needs both 4s. Without the repeat it is 4 and 2, which gives 6 instead of 14.
- **Starting the small slots at 0.** No value is below 0, so nothing ever enters them. On `[2, 3, 4, 5]` that returns 20 instead of 14.

### Cost

Each value takes at most four comparisons, so this is O(n) time. Four slots are kept however long the list is, so it is O(1) space.
