## Walk each gap in small steps

With two magnets, the balance point is the middle of the gap. A third magnet pushes too, and the point moves off the middle. With 100 magnets, no simple formula gives the place.

But we can test any place. Add up `1 / distance` for the magnets on its left, and again for those on its right. Then compare the two sums.

So walk across the gap and test as we go. Just past the left magnet, that magnet is very close, and the left side wins. Just before the right magnet, the right side wins. Somewhere between, the two sides change over, and that is the balance point.

The picture below walks both gaps of the second example in eight big steps each. In each gap, watch blue fall and orange rise. The walk stops at the first stop where orange is higher.

<figure data-figure="walk"></figure>

Big steps only tell us which step holds the point. In the first gap, the answer is somewhere between 0.375 and 0.5. To be within 0.001, the code takes steps of 0.001 and returns the middle of the last one.

That is correct but slow. Positions go up to 10,000, so there can be 10 million stops. Each one adds up as many as 100 pushes: a billion in all. With `D` stops in all, the time is O(n × D). The space is O(n).

## Binary search each gap

Look at the columns again. Moving right takes us away from every magnet on the left, so the left sum only falls. It brings us closer to every magnet on the right, so the right sum only rises. They can be equal only once in a gap.

So a single test rules out a whole side. If the left side is stronger at some place, it is stronger everywhere to the left of it in this gap. The balance point must be to the right. If the right side is stronger, the balance point must be to the left.

Test the middle, and half the range is gone. Do the same to the half that is left. Halving a range like this is called binary search. Here it searches a stretch of the line, not a list.

The picture below does this for both gaps of the second example, four rounds each. Green is the range left. Watch it close in on the balance point.

<figure data-figure="halving"></figure>

Four rounds are not enough. For the first gap they give 0.469, and the true point is near 0.451. The code does 50 rounds, and then the range is narrower than any error that matters.

### Why it is correct

The range always holds the balance point. At the start it is the whole gap. Each round drops only places where one side is surely stronger. A middle strictly between two magnets is never on a magnet, so we never divide by zero.

The direction is easy to get backwards. When the left side is stronger, move `lo` up, not `hi` down. On `positions = [1, 3, 4]` the backwards version ends up on a magnet instead of the balance point.

Returning the middle of each gap fails on the same input. Between 3 and 4 the middle is 3.5, but the magnet at 1 pushes the balance point to about 3.549.

### Cost

There are `n - 1` gaps, with 50 rounds in each, and every round adds up `n` pushes. That is O(n²) time. For 100 magnets it is about 500,000 pushes, not a billion. The answer holds `n - 1` values, so the space is O(n).

Why a fixed 50? The widest gap is 10,000. Halving it 24 times already leaves less than 0.001, so 50 is safely more than enough. A loop that runs until `lo == hi` may never end, because the two can settle on neighbouring decimals.
