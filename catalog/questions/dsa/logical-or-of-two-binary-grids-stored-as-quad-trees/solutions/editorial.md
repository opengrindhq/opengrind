## Expand both grids and rebuild

A quad-tree hides its cells. One leaf can stand for a single cell or for the whole grid, so the two trees rarely split in the same places.

The simple way is to undo the trees. Write both out into one grid of cells, with a 1 wherever either grid has a 1. Then build the smallest quad-tree from that grid. Scan a square: if every cell holds the same value, it is one leaf. If not, split it into four quarters and scan each of them.

The picture below does this for example 2. Watch the cells of the lower grid get scanned twice.

<figure data-figure="rebuild"></figure>

It is correct, because it follows the definition of smallest form exactly.

### Cost

A grid with side `n` has n² cells. Each level of squares may scan them all, and there are about log₂ n levels. That is O(n² log n) time and O(n²) space. A 512 by 512 grid has 262,144 cells. One deep corner is enough to make us write them all out, however few leaves the trees have.

## Combine the quarters

A quarter of the answer depends only on the same quarter of each grid. So walk the two trees together, one pair of matching squares at a time.

The picture below pairs the quarters of two small grids. Watch what happens once all four results are in.

<figure data-figure="pairs"></figure>

A leaf of 1 settles its square, because OR can't turn a 1 back into a 0. That is where we save work: a leaf can cover thousands of cells, and we never look at what the other tree holds there.

A leaf of 0 is different. It adds nothing, so the cells are those of the other tree. But that tree may be split where it needn't be. So treat the leaf as four leaves of 0 and keep pairing.

The picture below meets every kind of pair in two bigger trees. Watch the grey leaves, and the last quarter.

<figure data-figure="whole-squares"></figure>

Solving each quarter by itself and then joining the four results is called divide and conquer.

### Why it's correct

A leaf of 1, or two leaves of 0, give a leaf, which is already in smallest form. For any other square, suppose its four results are right.

If all four are leaves with one value, every cell of the square holds that value, so it must be one leaf. If two leaves differ, the square holds both values. If a result is an inner node, that quarter alone holds both. Either way the square has to stay split.

Three near-misses break this:

- Returning the other side whenever one side is a leaf. On `ones-leaf-beats-split` that throws away a leaf of 1 and returns a tree with 0s in it.
- Always keeping the four results. On `collapse-to-one` the cells are right, but the answer is four leaves of 1, not one.
- Handing back a leaf of 0's partner untouched. On `nested-redundant` its needless splits stay in the answer.

### Cost

Every pair we look at uses up at least one node of the input trees, and each takes constant work. So the time is O(N), where N is the number of nodes in both trees. If the trees split down to single cells, N is about n², and we only save the repeated scans. When large leaves are common, N is far smaller.

Beyond the answer, the space is the depth of the calls. The side halves each time, so that is O(log n), at most ten levels for a side of 512.
