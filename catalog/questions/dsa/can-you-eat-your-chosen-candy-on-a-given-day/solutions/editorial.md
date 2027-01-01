## Add up the counts for every query

You may eat one candy a day, the full cap, or anything in between. That is far too many ways of eating to try. We need to know what one day can reach without listing them.

Put the candies in eating order and number them from 0. Now only the two extremes matter.

- **The slowest:** one candy a day. Day `d` eats candy `d`. Every candy before it is gone by then, however you eat.
- **The fastest:** the full cap every day. By the end of day `d` you have eaten `(d + 1) × cap` candies. The last of them is number `(d + 1) × cap - 1`.

The picture below shows both for day 3 with a cap of 2. Watch the last step: the day can land on any candy between the two ends.

<figure data-figure="day-reach"></figure>

Nothing in between is skipped. Eating one candy more, on an earlier day or on the day itself, moves your place in the line by one. So you can stop anywhere between slowest and fastest.

The favorite type also covers a stretch of the line. Add the counts of the types before it, and that sum is the number of its first candy. Add its own count and subtract 1 for its last.

So each query compares two ranges, and the answer is yes when they share a candy. That takes two checks. The day must come no later than the type's last candy, and the type's first candy must be within the day's reach.

The picture below answers the four queries of the last example. The upper row shows the type, the lower row what the day reaches.

<figure data-figure="add-again"></figure>

Look at the grid of counts beside the queries. Every row reads the same counts again from the left. With 100,000 types and 100,000 queries, that can be 10 billion reads. The time is O(n × q), and the space is O(1) besides the answer.

## Keep the running totals

The counts never change between queries. So we can work out the total before each type once, and keep all of them in a list. These running totals are called prefix sums.

The picture below builds the list. Each step adds one count, and the total before a type is the number of its first candy.

<figure data-figure="totals"></figure>

Two neighboring totals now give the whole stretch of a type. The total before the type is its first candy, and the next total is one past its last. That is why the list ends with one extra total, the count of all candies. The picture below answers the same four queries this way. Each one reads two totals, whatever the type.

<figure data-figure="two-totals"></figure>

### Why both checks are needed

Two ranges miss each other in only two ways: one ends before the other starts, or the reverse. Each check rules out one of them.

- With only the reach check, a type that is already gone still gets a yes. On `candies_count = [1, 1, 1, 1]` and the query `[0, 3, 5]`, type 0 is gone after day 0, so the answer is `false`.
- Using `d × cap` for the reach forgets what you eat on the day itself. On `candies_count = [5, 3]` and the query `[1, 2, 2]`, day 2 ends on candy 5, the first of type 1. The answer is `true`, but `2 × 2 = 4` falls short of it.

The reach can be close to 10^18. In C++ and Java, multiply in 64-bit integers.

### Cost

Building the totals takes one pass over the `n` counts, and each of the `q` queries takes constant work. That is O(n + q) time. The list of totals takes O(n) space.
