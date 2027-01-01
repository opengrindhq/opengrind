## Walk out from every day

A good day depends on the days around it, and there may be many of them on each side. Checking one day is easy. Checking all of them without doing the same work again is the hard part.

Start with the direct way. Take each day with at least `time` days on both sides. Walk back from it while the guards never rise, up to `time` steps. Then walk on from it while they never fall, up to `time` steps. The day is good when both walks go the full distance.

The picture below runs this on the first example, where `time` is 2. Each row of the grid is one day, and each column is a step between two neighbouring days. Watch how often a column is filled.

<figure data-figure="every-day"></figure>

The answer is right, because every day is checked in full. But most steps are compared for two or three days, and a larger `time` makes it worse. With 100,000 equal days and a `time` of 30,000, there are 40,000 days to check, each with 60,000 comparisons. That is 2.4 billion comparisons. The cost is O(n × time) time, and O(1) space beyond the answer.

## Count the steps on each side first

Look at two neighbouring days. If the guards don't rise from one to the next, every stretch that ends at the first day goes on to the second. So the second day's count is the first day's count plus one.

Let `falling[i]` be the number of steps in a row, ending at day `i`, that never rise. If day `i` has more guards than the day before, the count is 0. Otherwise it is `falling[i - 1] + 1`. One comparison settles each day.

The picture below fills this row from left to right. The blue columns are the stretch being counted.

<figure data-figure="falling-pass"></figure>

The other side works the same way, in mirror image. Let `rising[i]` be the number of steps in a row, starting at day `i`, that never fall. It is built from the day after, so this walk goes from right to left.

<figure data-figure="rising-pass"></figure>

These two rows are what people call prefix and suffix counts: one sums up what lies to the left, the other what lies to the right. Now each day is answered by reading two numbers.

<figure data-figure="both-counts"></figure>

### Why it's correct

`falling[i]` is the longest stretch that never rises and ends at day `i`. If it is at least `time`, then the last `time` steps before the day never rise. If it is smaller, one of those steps rises, or the list starts too soon. The same holds for `rising[i]` and the days after.

That also covers the room on each side. A day with fewer than `time` days before it can't have a count that large, so no separate check is needed.

Two details break a near-miss:

- Equal days count on both sides, so compare with `>=` and `<=`. With a strict comparison, `[2, 2, 2, 2, 2, 2]` and `time = 2` gives no days instead of days 2 and 3.
- A count has to be at least `time`, not above it. In the first example, day 3 has a rising count of exactly 2, and it is the only good day.

### Cost

Three walks of the list, each with constant work for a day, take O(n) time. The value of `time` no longer matters. The two rows of counts take O(n) space.
