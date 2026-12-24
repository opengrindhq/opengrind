## Pairs grouped by distance

The rule is easy to state: match the closest free worker and bike, again and again. What's hard is finding that closest pair each time without measuring everything again.

It is tempting to go through the workers in order and give each one its nearest free bike. The picture below tries that on the fourth example.

<figure data-figure="worker-by-worker"></figure>

Worker 2 ends up 7 away from its bike. It was only 3 from bike 0, the closest pair on the whole campus. The rule looks at all the workers at once, so our code must too.

### Look at every pair, every time

The direct way follows the rule word for word. Measure every free worker against every free bike, match the closest pair, and start again.

It is correct, but it repeats itself. With 1,000 workers and 1,000 bikes, one round measures up to a million pairs, and there are 1,000 rounds. That is O(n² × m) time.

### One order is enough

Handing out a bike changes no distance. It only uses up one worker and one bike. So the order of the pairs, from closest to farthest, stays the same from start to finish.

That means we can put the pairs in order once and read them once. If both sides of a pair are free, match them. If either is taken, skip the pair for good, because a taken worker or bike never becomes free again.

We could sort all the pairs by distance, then worker, then bike. But distances here are small whole numbers, from 1 to 1998. So give each distance its own column, and drop each pair into its column.

The picture below fills the columns. Watch where a pair lands when its column isn't empty.

<figure data-figure="line-up"></figure>

We measured the workers in order, and for each one the bikes in order. So every column is already in tie order, with no sorting at all. Grouping items by a small whole-number key like this is called bucket sort.

Now read the columns from left to right, each from top to bottom. The picture below does that, and draws each match on the campus.

<figure data-figure="walk"></figure>

Compare it with the first picture. Worker 2 gets bike 0 this time, because their pair is read before any other.

### Why it's correct

When we reach a pair with both sides free, every earlier pair has been matched or skipped. So no free pair is closer, and none that ties has a lower index. That is exactly the pair the rule asks for.

Every worker gets a bike. There are at least as many bikes as workers, and every worker is paired with every bike somewhere in the columns.

### Three slips

- **Letting each worker choose in turn.** On the test `greedy-by-worker`, worker 0 takes a bike that is 2 away from it but only 1 away from worker 1. That returns `[0, 1]`, and the answer is `[1, 0]`.
- **Measuring in a straight line.** On the test `euclid-trap`, both workers are 2 from bike 0 by Manhattan distance, so worker 0 wins the tie. In a straight line, worker 1 looks closer, and the answer flips.
- **Letting the later pair win a tie.** On the third example, giving the tie to the higher worker index returns `[1, 0]` instead of `[0, 1]`.

### Cost

Each of the n × m pairs is measured once, placed once and read at most once. The number of columns never passes 1,999. So the time is O(n × m), about a million pairs at the largest size.

The columns hold every pair, so the space is O(n × m) too. Sorting the pairs would add a factor of log(n × m) to the time.
