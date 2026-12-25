## Try every root

Keys with many searches should sit near the top. But keys must also stay in order, so lifting one key can push others down. We can't tell which key belongs on top.

So start with what a root does. The keys before it form the left side, and the keys after it form the right side. Each side is a smaller tree of its own. A side is always a run of neighbouring keys, because the keys are in order.

What does putting a root on top of its sides cost? The picture below takes one side alone, then hangs it under a root. Each count stands once in every level its searches pass. Watch what happens to the blue block.

<figure data-figure="one-level-down"></figure>

Hanging a side one level lower doesn't change its own cells. It only adds a new top row, with every count of the run in it once. So for any root:

cost of a run = the sum of its counts + the left side's cost + the right side's cost

The sum is the same for every root. The two sides don't affect each other, so each should be as cheap as it can be.

The simplest way is to try every key as the root and solve both sides in the same way. The picture below does this for the first example. At the last step, look at the orange boxes.

<figure data-figure="every-root"></figure>

It is correct, because some key must be the root and we tried each one. But the same runs are solved again and again. Each extra key triples the number of calls, so this takes O(3ⁿ) time. The calls go at most `n` deep, which is O(n) space.

## Best cost for every run of keys

There are not many different runs. A run is only a first key and a last key, so 200 keys have 20,100 of them. Solve each run once and write its cost down.

Both sides of a root are shorter than the run itself. So go from short runs to long ones, and both sides are ready when we need them.

The picture below fills the grid for the first example. A run starts at its row's key and stops just before its column's key. Watch the blue and orange cells: they are always filled before they are read. The top right cell is the whole list.

<figure data-figure="runs"></figure>

Solving every run of a list from short to long is called interval dynamic programming.

### Why not put the heaviest key on top?

It is tempting to always pick the key with the most searches. The picture below tries that on counts 5, 4 and 4.

<figure data-figure="heaviest-first"></figure>

The heaviest key saves one level for itself. But at one end of the list it pushes all the others to one side, and they go deeper. Always picking the middle key fails too. With counts 10, 0 and 0 it costs 20, but the best tree costs 10.

### Watch the empty side

A root at the end of a run has no keys on one side. In the code, a run goes from `i` up to but not including `j`, so an empty run has `i` equal to `j` and costs 0. That is why the grid has one more row and column than there are keys.

### Cost

There are about `n²/2` runs, and each tries at most `n` roots. That is O(n³) time, about 1.4 million tries for 200 keys. Running sums of the counts, called prefix sums, give any run's sum in one subtraction. The grid takes O(n²) space.
