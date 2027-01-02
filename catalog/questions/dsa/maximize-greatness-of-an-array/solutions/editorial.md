## Give each position the smallest value that wins

A big value beats almost anything. A small one beats only the smallest values. So the hard part is choosing which value to spend on each position.

Spend as little as possible. Go through the positions, and give each one the **smallest** unused value that beats the original value there. If no unused value is bigger, that position can't win.

The picture below walks the third example. Each step is one position, and fills one row of the grid.

<figure data-figure="smallest-winner"></figure>

It is correct. Suppose a best order gives this position a bigger value than it needs. Swap it for the smallest one that wins. If that smaller value was winning elsewhere, the bigger value wins there too.

Suppose instead the best order lets this position lose. Hand it the small value, and at most one other win is lost. Either way the count is no lower.

But every position looks at every value. That is O(n²) time, and 100,000 values make 10 billion looks. The space is O(n), for a used mark on each value.

## Sort, then let each win go to the smallest waiting value

We only count the wins, so the order of the positions doesn't matter. Sort the values, and use the sorted list twice: as the original values to beat, and as the values to hand out.

It is tempting to send the largest value against the smallest. Watch where the 9 goes.

<figure data-figure="both-ends"></figure>

The 9 beats the 1, but the 2 could have done that. Nothing else can beat a 6, so a win is lost.

Go from the small end instead. Take the values from smallest to largest. Compare each one with a single original value, the smallest still waiting to be beaten.

- **It only ties.** Every other waiting value is at least as big, so this value beats none of them. Skip it, and the same original value keeps waiting.
- **It is bigger.** Count a win and move on to the next waiting value. Every later value is at least as big as this one, so it suits the others at least as well.

The picture below runs this on the same example. Watch the grid: each step looks at one pair, and crosses out the pairs that no longer matter. The scan looked at all 25 pairs. This one looks at 5.

<figure data-figure="walk"></figure>

Always taking the choice that looks best now, and never undoing it, is called a **greedy** algorithm. Moving two positions along a sorted list as you go is called **two pointers**.

### Why nothing is missed

A value is skipped only when it can't beat anyone still waiting. It might beat a value already beaten, but moving it there adds no win. Every other value wins once, so no useful value is wasted.

The skipped values still go into `perm`. They fill the positions that don't win, in any order.

### The traps

- **Counting a tie.** With `nums = [5, 5, 5]` no position can win, so the answer is 0. Comparing with `>=` returns 3.
- **Moving the waiting position on a tie.** The waiting value hasn't been beaten yet, so it stays. Moving it every time compares each value with itself, and the answer is always 0.

### Cost

Sorting takes O(n log n) time. The walk after it looks at each value once, so it adds only O(n). The sorted copy takes O(n) space.

### The count without the walk

There is a shortcut. If the most common value appears `k` times, the answer is `n - k`.

Call that value `m`, and look at the positions holding `m` or more. Only values above `m` can win there, and there are `k` fewer of those than positions. So at least `k` positions lose.

To lose no more than `k`, split the list into `k` groups with no repeats inside a group. In each group, every value but the largest is beaten by the next one up. Counting repeats with a hash map, which stores a count for each value, takes O(n) time on average.
