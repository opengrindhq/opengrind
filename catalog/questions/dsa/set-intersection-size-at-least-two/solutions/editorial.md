## Sort by end and keep the two largest picks

One number can count for many intervals, but every interval needs two. Which numbers are shared the most?

The simplest way is to try every set of whole numbers, smallest sets first. With only 30 numbers on the line there are already about a billion sets. That is far too slow, so we need a reason to pick a number and never go back.

Look at the interval that ends first. Two of our numbers must lie inside it. The picture below tries two places for them on the fourth example, with each interval drawn as a bar.

<figure data-figure="slide"></figure>

Sliding a number right, up to that end, never takes it out of another interval, because no other interval ends sooner. It may bring the number into intervals that start later. So the last two numbers of that interval are the best two.

### One pass, by end

Now sort the intervals by end and take them in that order. Each one asks how many picked numbers it already holds:

- **None:** pick its last two numbers.
- **One:** pick one more, its end.
- **Two or more:** pick nothing.

To count them, we need only the two largest picks. Call them `prev` and `last`. No pick is past the current end, so a pick is inside when `start` is at or before it. If the interval starts after `last`, it holds none. If it starts after `prev` but not after `last`, it holds one. Otherwise it holds both.

Watch the orange stripes in the picture below. They are `prev` and `last`, and each bar is compared with those two alone.

<figure data-figure="walk"></figure>

Making the choice that looks best now, and never undoing it, is called a greedy algorithm.

### Why it is safe

We add a number only when the current interval is short, and only as many as it lacks. Those numbers must lie inside it, so none is past its end.

Every interval still to come ends there or later. So take any other choice and slide it right, to the last free places in the current interval. The current interval keeps its two, and no later interval loses a number. The earlier intervals have their two already. So no other choice can do better.

### When two intervals end together

For equal ends, the interval with the larger start must go first. It has fewer numbers to choose from, and the longer one holds everything it holds.

The picture below takes the longer one first, on `[[5, 6], [3, 5], [0, 2], [2, 5]]`.

<figure data-figure="tie"></figure>

The end was picked already, so picking it again adds to the count but not to the set. With the larger start first, this never happens. Here are the same four intervals in the right order.

<figure data-figure="tie-right"></figure>

### Near misses

Sorting by start fails too. We compare only starts with `prev` and `last`, and that works because no pick is past the current end. On `[[1, 10], [2, 3], [4, 5]]`, sorted by start, the long interval picks 9 and 10. The other two start before 9, so they look full with nothing inside. The count is 2, but the answer is 4.

The starting values of `prev` and `last` matter as well. They must be below every start. Starts can be 0, so if both begin at 0, the interval `[0, 1]` looks as if it holds two picks. The code begins at -2.

### Cost

Sorting `n` intervals takes O(n log n) time. The pass after it does constant work for each interval, so the sort decides the total. The sorted copy takes O(n) space, and the pass itself keeps only three numbers.
