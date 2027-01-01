## Check every pair of shared numbers

Trying to build `arr3` is hard to get right: at each step you must guess which array to take from. But we are only asked whether one exists. So look for what could make it impossible.

Take two numbers that are in both arrays. If `arr1` has 40 before 30, then `arr3` must have 40 before 30. If `arr2` has them the other way round, `arr3` must do that too. Each number appears only once in `arr3`, so it can't do both.

Call that a clash. A number in only one array can't be part of one, because the other array says nothing about it.

The simplest check tries every pair. First record the position of each number of `arr2` in a hash map, a table that finds a number in one lookup. Then, for each two numbers of `arr1` that `arr2` also holds, compare their positions.

The picture below does this on the fourth example. The grid has a cell for every pair, and each step checks one row.

<figure data-figure="every-pair"></figure>

It is correct, but 100,000 numbers make about 5 billion pairs. That is O(n² + m) time, which is too slow. The hash map takes O(m) space.

## Check positions in one pass

Suppose the shared numbers seen so far go forward in `arr2`: each sits after the one before it. Then the last one is the furthest along.

If the next shared number sits after that last one, it sits after all the earlier ones too. So one comparison settles it against every number before it.

Keep that furthest position in `last`, starting at -1. Walk `arr1`, skip what `arr2` doesn't hold, and compare each position with `last`. If it is smaller, return false. Otherwise it becomes the new `last`.

The picture below draws the walk as hops along `arr2`. In the grid, watch a whole column turn blue after one comparison. Then watch the hop to 30 go back.

<figure data-figure="hops"></figure>

When the walk ends without a hop back, the answer is true. That happens on the first example.

<figure data-figure="all-forward"></figure>

### Why no clash is enough

A clash makes `arr3` impossible. But does having no clash make it possible? Yes, and we can say how to build it.

Write down the shared numbers, in the order both arrays agree on. Between two of them, put the numbers only `arr1` has there, then the numbers only `arr2` has there. Do the same before the first and after the last. Both orders are kept and nothing repeats.

<figure data-figure="fill-gaps"></figure>

With no shared numbers at all, nothing can clash, so the answer is true: put one array after the other.

### The trap

It is tempting to compare only the first and last shared numbers. On `arr1 = [1, 2, 3, 4, 5, 6]` and `arr2 = [1, 3, 2, 4, 6, 5]`, those are 1 and 6, and they agree. But 2 and 3 are swapped in the middle, so the answer is false.

### Cost

Recording `arr2` takes `m` steps and walking `arr1` takes `n`, each with one lookup. That is O(n + m) time. The hash map holds every number of `arr2`, so it is O(m) space.
