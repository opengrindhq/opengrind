## Try every split

We want the closest two points in any group to be as far apart as possible. But every point can go in either group, and one bad pair spoils a whole split.

The simplest way is to try every split. For each one, find the closest two points that share a group. Keep the largest of those distances.

The picture below does this on the first example. Each row of the table is one split.

<figure data-figure="every-split"></figure>

No split is skipped, so the answer is right. But each extra point doubles the number of splits, and each split compares every pair. That is O(2^n × n²) time and O(n) space. With 300 points it would never finish.

## Search the distance and check the groups

Turn the question round. Don't look for the best split. Guess a distance `d`, and ask if some split keeps every two points in a group at least `d` apart.

This is far easier to answer. Two points closer than `d` can't share a group, so link them. Then put one point in a group. The points linked to it must go in the other group, their neighbours must come back to the first, and so on. After the first point, nothing is a choice.

The picture below works through one guess on the fourth example. Watch how one colour decides the rest.

<figure data-figure="forced"></figure>

If a link ever joins two points of the same group, the guess fails. This check is called two-colouring, or testing whether a graph is bipartite. Points with no path of links between them don't affect each other, so the check starts again from any point that has no colour yet.

Now look at what a larger guess does. It keeps every link and may add more. So once a guess fails, all larger ones fail, and below a guess that works, all smaller ones work. That lets us halve the range of guesses each time, which is binary search.

The picture below runs the search on the first example. Watch the green and red guesses close in on each other. The first twelve guesses all fail, so they share one step.

<figure data-figure="halving"></figure>

### Why it is correct

When `d` works, every pair that shares a group is at least `d` apart, so the answer is at least `d`. When `d` fails, every split puts some pair closer than `d` together, so the answer is less. The largest guess that works is therefore the answer.

If no points are linked, the check gives them all one colour. Moving any one point to the other group makes a proper split, and brings no pair closer.

### Two traps

Link only the pairs closer than `d`. A pair exactly `d` apart may share a group. Using `<=` returns 6 on the first example instead of 7.

Two points must be handled on their own. Each goes alone, so no pair shares a group and the answer is 0. Without that case, every guess works. On (0, 0) and (5, 9), the search climbs to 40000.

### Cost

The largest possible distance is 40,000, so the search makes about 16 guesses. Each check compares every pair of points, which is O(n²). With `D` for that largest distance, the time is O(n² log D). That is about 1.4 million comparisons for 300 points. The colours and the stack take O(n) space, because links are worked out when needed and never stored.
