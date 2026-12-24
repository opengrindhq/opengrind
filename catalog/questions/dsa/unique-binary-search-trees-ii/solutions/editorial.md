## Try each value as the root

Drawing the trees by hand works for 2 or 3 values. For 8 values there are 1,430 trees. It is easy to miss one, or to draw one twice.

So don't draw whole trees. Ask only which value is at the root. Once that is chosen, the search rule settles the sides: smaller values go left, larger values go right. All that is left to choose is the shape of each side.

How do the two sides combine? The picture below puts 3 at the root of five values. Watch what stays the same along a row, and down a column.

<figure data-figure="pairs"></figure>

Neither side limits the other. So every left tree goes with every right tree, and each pair is a tree of its own.

Where do the side trees come from? Each side is a run of values, such as 4 to 5. That is the same question on a smaller range, so ask it the same way. A function that asks itself a smaller question like this is recursive.

The asking stops at a range with no values. It has exactly one tree, the empty one. The picture below shows every range asked for with two values. Watch the ranges with no values: each still gives 1 tree.

<figure data-figure="two-values"></figure>

Now three values. Watch the trees made for a smaller range come back as a blue or an orange side.

<figure data-figure="three-values"></figure>

Splitting a problem into separate parts and joining their answers is called divide and conquer.

### Why each tree appears once

Take any valid tree. Its root is one of the values we try. Its two sides are trees on the smaller and the larger values, so both are in our lists, and their pair gets joined. Nothing is missed.

Nothing repeats either. Two trees with different roots differ. With the same root, two different pairs differ on at least one side.

### Two easy mistakes

An empty range must return a list holding one empty tree, not an empty list. With an empty list there is nothing to join, so no tree is ever made. Even `n = 1` returns nothing.

Use all the pairs. Joining each left tree with only the first right tree gives 4 trees for `n = 3`. One of the two trees with 1 at the root is lost.

### Cost

The number of trees is a Catalan number, `C(n)`. It grows close to fourfold with each extra value, and no method can avoid making that many trees.

Each join makes one node and takes constant time, because trees share their sides instead of copying them. All the joins together, smaller ranges included, come to O(C(n)). For `n = 8` that is 7,832 joins for 1,430 trees. Writing the trees out takes `n` steps for each, so the total is O(n · C(n)) time.

The nodes made take O(C(n)) space. The calls go at most `n + 1` deep.
