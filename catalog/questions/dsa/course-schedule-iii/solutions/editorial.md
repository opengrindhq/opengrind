## Try every total time

Two courses that each fit alone may not both fit. With 10,000 courses, there are far too many groups to try.

First, settle the order. Suppose a plan takes two courses one after the other, and the second has the earlier last day. Swap them. The pair still ends on the same day, so nothing after it moves. The course due sooner now ends sooner. The other ends where the pair ended before, and that was early enough for the stricter last day. So we never lose anything by taking courses in order of last day.

Now go through the courses in that order. For each one, she takes it or leaves it. All that matters about the past is how many days are used and how many courses that bought.

So keep a table, `best[t]`: the most courses that take exactly `t` days in total, or -1 if none do. A course can extend any total that leaves room for it before its last day.

The picture below fills one row for each course. Watch the blue counts slide right into green. The code keeps a single row and updates it from right to left, so no course is counted twice.

<figure data-figure="every-total"></figure>

This is correct, because no useful plan is dropped. With `T` as the latest last day, each course goes through up to `T` totals. That is O(n × T) time, about 100 million updates at the limits. The sorted courses and the table take O(n + T) space.

## Drop the longest course when late

Keep the same order, but keep only one plan. The simplest rule takes each course that still fits. The picture below shows where that goes wrong.

<figure data-figure="never-give-up"></figure>

The 5-day course fitted when it came. It then kept out two shorter courses. We couldn't have known that when we took it, but we don't need to. We can change our mind later.

So take every course. When the days used pass its last day, one course has to go. Each course counts as one, so give up the one that frees the most days: the longest taken so far, this one included.

To find the longest quickly, keep the durations in a max-heap, a structure that hands back its largest item fast. In the picture below, watch the 5-day course go when the 4-day one arrives.

<figure data-figure="give-up-longest"></figure>

### Why it works

Dropping a course never makes another one late. Courses before it don't move, and courses after it start earlier. The new course fits too. It is no longer than the one dropped, so the days used are no more than before it came.

The plan also stays the best possible. After every course, it holds as many courses as any plan could, in the fewest days for that many. If the new course doesn't fit after that plan, it can't fit after any other plan with as many courses. So the count can't grow, and dropping the longest keeps the days as few as possible.

Always dropping the newest course is the near miss. On `[[2, 6], [5, 5], [2, 6]]` it returns 1, but the answer is 2.

### Cost

Sorting takes O(n log n) time. Each course enters the heap once and leaves at most once, at O(log n) each. The total is O(n log n) time and O(n) space.
