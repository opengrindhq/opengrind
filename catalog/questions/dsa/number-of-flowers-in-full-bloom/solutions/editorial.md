## Check every flower for every person

One person's answer is easy: look at each flower and see if it is in bloom that day. The trouble is that there are many people, and each brings a new day.

A flower is in bloom on day `t` when `start <= t <= end`. So for each person, go through all the flowers and count those that pass.

The picture below runs this on the fourth example. The orange stripe stands on the person's day. Watch the grid: every person fills a whole row, looking at the same flowers again.

<figure data-figure="every-check"></figure>

This is correct, because no flower is skipped. But it takes O(n · m) time for `n` flowers and `m` people. With 50,000 of each, that is 2.5 billion checks. It needs O(1) space beyond the answer.

## Count starts and ends in sorted lists

We don't need to know which flowers are in bloom, only how many. That number is the flowers that have started, minus the ones already over.

The picture below counts both parts for the same three people. Watch which flowers get crossed out: they are always blue ones.

<figure data-figure="two-counts"></figure>

The subtraction works because a flower that is over must have started first. So every flower we take away was counted, exactly once.

Now the two counts need only days, not flowers. Put all the start days in one list and all the end days in another, and sort each. The lists no longer line up flower by flower. That is fine, because each list is only counted.

In a sorted list, the days that count sit together at the left. So we only need the place where they stop. Look at the middle day. If it counts, so does everything before it. If it doesn't, neither does anything after it. Each look settles about half of what is left. This is binary search.

The picture below counts the starts at or before each person's day.

<figure data-figure="starts-search"></figure>

The ends need one change: an end on the day itself doesn't count, because that flower is still in bloom. Watch day 7, which is one of the ends.

<figure data-figure="ends-search"></figure>

So sort both lists once, then answer each person with two searches and a subtraction. The picture below puts it together.

<figure data-figure="walk"></figure>

Many languages have this search built in. In Python it is `bisect_right` for the starts and `bisect_left` for the ends. In C++ it is `upper_bound` and `lower_bound`.

### The two boundary days

The two searches differ by one sign, and both signs matter:

- **Starts at or before `t`.** The first day counts, so a flower that starts on day `t` is in. With a strict "before", `flowers = [[3, 6]]` on day 3 gives 0, but the answer is 1.
- **Ends strictly before `t`.** The last day counts too, so a flower that ends on day `t` is not over. With "at or before", `flowers = [[2, 5]]` on day 5 gives 0, but the answer is 1.

### Cost

Sorting the two lists takes O(n log n). Each person then needs two searches of O(log n), which is at most 16 looks each for 50,000 flowers. In total that is O((n + m) log n) time. The two lists take O(n) space beyond the answer.
