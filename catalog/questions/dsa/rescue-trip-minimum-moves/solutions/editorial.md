## Try each person as the first pickup

Everyone has to be carried to the tower, one at a time. What you choose is the order. With 100,000 people, there are far too many orders to try.

But look at any trip after the first. It leaves the tower, reaches one person and comes back. Its length is twice that person's distance from the tower, whenever it happens. So the order of the later trips changes nothing. The only choice that matters is who goes first.

That gives a simple method. Let each person go first in turn, add up all the trips, and keep the smallest total.

The picture below does this for the fourth example. Each row is one choice of first person.

<figure data-figure="try-each-first"></figure>

Compare the rows. Each column holds the same number except in one place, the orange cell. Every row adds up the same round trips again.

With `n` people there are `n` rows of `n` trips. That is O(n²) time, or 10 billion additions for 100,000 people, which is too slow. The list of trips takes O(n) space.

## Round trips plus one start trip

If only one trip differs, we don't need to add up a whole row. We need the sum of the round trips once, and then the change that one trip makes.

The picture below takes person p2, the far corner, and compares the two trips they could have.

<figure data-figure="swap-one-walk"></figure>

The walk back is the same both times. Only the walk out changes, from `to_tower` steps to `from_start` steps. So the extra cost of fetching someone first is `from_start - to_tower`. It is negative when the start is closer to them than the tower is.

So one pass is enough. For each person, add the round trip to the total, and keep the smallest extra. At the end, add the two. The picture below runs this. Watch the last column: it falls when a better first person turns up.

<figure data-figure="one-pass"></figure>

The round trips add up to 36, and the smallest extra is −5. The answer is 31, the best row of the first picture.

### Why it's correct

Once the first person is fixed, the total is all the round trips plus that person's extra. The round trips are the same for every choice. So the smallest total comes from the smallest extra.

Choosing the person nearest the start looks just as good, but it isn't. In the fourth example, p1 is one step from the start, and p2 is four steps away. Fetching p1 first saves 3 steps, because they are only 4 from the tower. Fetching p2 first saves 5. The nearest-first rule returns 33 instead of 31.

The smallest extra can also be positive. Someone must go first, even when that costs more than a round trip. Starting `best_extra` at 0 would skip that cost. With one person who is far from the start and near the tower, as in the test `single-far-end`, it returns 8 instead of 13. So start it with no value at all, or with infinity.

### Cost

Each person takes a few subtractions and additions, so this is O(n) time. Only the total and the smallest extra are stored, so it is O(1) space.

Adding up distances and then making the one choice that costs least is a greedy method. It is safe here because that choice affects nothing else.
