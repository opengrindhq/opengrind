## Check each value against every interval

An interval can cover many values, and a gap can be a single value wide. So looking at the two ends of the range is not enough. In `ranges = [[1, 3], [5, 7]]`, the values 1 and 7 are both covered, but 4 is not.

The direct way is to skip nothing. For each value from `left` to `right`, ask the intervals one by one until one covers it. A value that no interval covers is a gap, and the answer is `false`.

<figure data-figure="ask-each"></figure>

Every value is asked about, so no gap is missed. The cost is that each value may ask every interval. With `n` intervals, that is O(n × (right − left + 1)) time and O(1) space. The limits allow at most 50 values and 50 intervals, so at most 2,500 questions. That is fast enough here. With more values and more intervals, it would not be.

### The end belongs to the interval

The easy slip is to write `value < end`. The picture below does that on `ranges = [[2, 4], [5, 8]]`, for the range 2 to 8.

<figure data-figure="end-left-out"></figure>

The comparison has to be `value <= end`, because 4 is part of the interval from 2 to 4.

## Mark the changes, then sweep

In the first run, value 2 got the same answer as value 1, and we still had to ask. The number of intervals covering a value changes only where an interval starts, or just after one ends. If we write those changes down once, we can add them up and never ask an interval again.

So keep a row of marks, one box for each value. For each interval, add 1 at `start` and take 1 away at `end + 1`. Watch box 5 below, where one interval has ended and the next starts.

<figure data-figure="write-marks"></figure>

Now sweep the values from 1 and keep a running total of the marks. From `left` on, a total of 0 is a gap.

<figure data-figure="sweep"></figure>

And here is the range with a gap, from the first run:

<figure data-figure="sweep-gap"></figure>

A row of changes like this is called a difference array. The running total over it is a prefix sum.

### Why the total is right

Take one interval and one value. Before the start, the interval has added nothing. From its start to its end, it has added 1. After its end, it has added 1 and taken it away, which makes 0. So the total counts exactly the intervals that cover the value. Overlapping and repeated intervals only make the total larger, and their order doesn't matter.

Two details are easy to miss:

- The sweep starts at 1, not at `left`. For `[[2, 4], [5, 8]]` with `left = 3`, a sweep from 3 never adds the mark at 2. It would call 3 a gap.
- An interval can end at 50, so the marks need a box 51. The code keeps 52 boxes, numbered 0 to 51.

### Cost

Each interval writes two marks, and the sweep reads at most one box for each value. That is O(n + m) time, where `m` is the largest value. The marks take O(m) space. At these limits both approaches are fast. The sweep pulls ahead when there are many intervals and a wide range to check.
