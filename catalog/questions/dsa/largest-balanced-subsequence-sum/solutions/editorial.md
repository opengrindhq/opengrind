## Check every earlier position

A large value may not be allowed after another large one, and a negative value may only be in the way. We can't tell early which choice leads to the largest sum.

So work out one number for each position: its **best total**, the largest sum of a balanced subsequence that ends there.

The rule only looks at neighbouring chosen positions. So to add a value, we need to know which position came just before it, and nothing earlier. Look at every earlier position this value may follow, and take the largest best total among them. If that is negative, or there is none, the value starts alone.

The picture below checks every pair of the first example.

<figure data-figure="check-pairs"></figure>

It is correct because a balanced subsequence ending here is either this value alone, or a balanced one ending at some earlier position with this value added. We try them all.

But 100,000 positions make about 5 billion pairs. That is O(n²) time and O(n) space, which is too slow.

### The tempting shortcut

It is easy to compare only the values, as in the longest increasing subsequence. The picture below follows that wrong rule. Watch position 4.

<figure data-figure="distance-forgotten"></figure>

## Keep a prefix maximum over adjusted values

The rule uses two values and two positions. Move each position next to its own value:

`nums[q] - q >= nums[p] - p`

Call `nums[i] - i` the **adjusted** value of position `i`. Now the whole rule is one comparison: the adjusted value must never drop.

The picture below does this on the same seven values. Watch which earlier adjusted values turn green.

<figure data-figure="never-drop"></figure>

This alone saves nothing, because each position still looks back at all the others. But the green ones are now easy to describe: everything up to one adjusted value. We want the largest best total there. That is a prefix maximum, the largest of everything from the start up to some point.

So store the totals in order of adjusted value, not of position. Sort the distinct adjusted values and give each a rank, from 1. Then cut the ranks into blocks, each keeping the largest total it covers. This is a Fenwick tree, also called a binary indexed tree.

<figure data-figure="blocks"></figure>

In code, block `j` covers `j & -j` ranks. The next picture runs the whole method.

<figure data-figure="totals-in-blocks"></figure>

### Why it is correct

The blocks read cover every rank up to this one exactly once, and none above. Only earlier positions have been stored so far. So the read finds the same total as looking back one by one. A stored total never gets smaller, so a block that keeps the larger one never has to forget anything.

Three details break near-misses:

- **Read this position's own rank too.** A rise exactly equal to the distance is allowed. Without it, `[1, 2]` gives 2, not 3.
- **Count a negative total as 0.** Otherwise `[6, -1, 5, -4, 6, 0, 9]` gives 14, not 15.
- **Don't start the answer at 0.** For `[-4, -3, -1]` the answer is -1.

In C++ and Java, the totals need 64 bits: the test `climbing` passes 12 trillion.

### Cost

Sorting takes O(n log n). Each position then does one read and one store, and each touches at most 17 blocks for 100,000 ranks. So the time is O(n log n), and the space is O(n).
