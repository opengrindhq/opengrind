## Try every way to give out the pills

A pill can rescue a weak worker or lift a strong one to a hard task. We don't know which is worth more.

Suppose the pills were already given out. Then every strength is fixed, and the rest is easy. Sort the tasks and the workers. Go from the weakest worker up, and let each one take the easiest task left if they can.

So the simplest way is to try every set of workers who could get the pills. The picture below does this on the fourth example, where one pill adds 5. Watch the bottom row fill in, one choice at a time.

<figure data-figure="every-pill-choice"></figure>

It is correct, because no way of giving out the pills is skipped. Holding a pill back never helps, so we only try sets that use them all.

With `m` workers there are `2^m` sets to go through, and each one tried sorts the workers again. That is O(n log n + 2^m × m log m) time and O(n + m) space. Fifty thousand workers are far out of reach.

## Binary search on the count, then match with a sorted window

Ask a smaller question: can exactly `k` tasks be finished? Use the `k` easiest tasks and the `k` strongest workers, since any others are only harder to match. Now every one of those workers must take a task.

Go from the weakest of them up. Each worker meets one of three cases:

- **They can do the easiest task left alone.** They take it, and no pill is spent.
- **They can't, but a pill is left.** They take the pill, and the hardest task it lets them reach.
- **Neither.** One worker has nothing to do, so `k` is too many.

The picture below checks three counts on the fourth example: 3, then 5, then 4. Watch which task the pill goes to.

<figure data-figure="one-count"></figure>

The tasks in reach are kept in order, easiest first. Stronger workers only add harder tasks at the back. We take from the front without a pill, and from the back with one. A list open at both ends like this is a deque.

### Why each choice is safe

Say a worker can do the easiest task alone, but some plan gives it to a later worker. Let the two swap tasks. The later worker is at least as strong, so the plan still works and needs no extra pill.

Now say a worker needs a pill. Every task in reach costs them that same pill. If a later worker had the hardest one, the two could swap, and the later worker's task would only get easier.

Spending the pill on the easiest task breaks this. In `easiest-pill-trap`, the tasks are 1 and 2, the workers are 0 and 1, and the pill adds 4. Lift the 0 to do the 1, and the other worker can't do the 2. That finishes 1 task instead of 2.

### Find the largest count

If `k` tasks can be finished, so can `k - 1`: leave one out. So the counts that work come first, and the ones that fail come after. We can find the border by halving, which is a binary search.

<figure data-figure="halve-counts"></figure>

When `mid` works, it may be the answer, so `low` moves onto it. When it fails, `high` moves below it. `mid` is rounded up, or the loop would never end with two counts left.

### Cost

Sorting takes O(n log n + m log m) time. In one check, each task enters the deque at most once and leaves at most once, so a check is O(k). The search makes about log(min(n, m)) checks. The total is O((n + m) log(n + m)) time. The sorted lists and the deque take O(n + m) space.
