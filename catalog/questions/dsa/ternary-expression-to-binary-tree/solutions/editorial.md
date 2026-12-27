## Split at the matching colon

The first letter is the root, and its true branch starts right after its `?`. The hard part is where that branch ends. It can hold more conditions, and each brings a colon of its own.

So count. Add one at each `?` and take one away at each `:`. The count is how many question marks still have no colon. When it returns to 0, the colon you are on belongs to the first `?`.

The picture below finds that colon in the second example. Watch the first colon: the count is still 1 there, so it belongs to `b`.

<figure data-figure="which-colon"></figure>

Splitting at the first colon is the tempting mistake. In `a?b?c?d:e:f:g` it leaves `e:f:g` for the false branch, which is no expression at all.

Now both branches are known, and each is a whole expression. The same steps build it, down to single letters. The picture below builds all five nodes this way.

<figure data-figure="split"></figure>

It is correct, but a deep branch is read again for every condition above it. With `n` characters that can reach O(n²) time. If each true branch holds the next condition, a string of 9,997 characters costs about 12 million character reads. The texts kept while the calls wait can also take O(n²) space. The calls go one deeper with each condition, so a long chain can use up the call stack.

## Read from the right with a stack

A condition can only be built once both of its branches are. Both lie to its right. **So read the string from the right, and every branch is finished before its condition arrives.**

A finished subtree then has to wait. Which ones does a condition need? In `c?t:f` the true branch `t` comes right after the `?`, so reading from the right finishes it last. It is the newest subtree waiting. The false branch `f` was finished just before it, so it is the next newest.

Taking the newest first is what a stack does: a pile where you add and remove only at the top. For each character, from the last to the first:

- **`?` or `:`** Skip it.
- **A letter with no `?` after it** is a leaf. Put it on the stack.
- **A letter with a `?` after it** is a condition. Take the top subtree as its left child and the next one as its right child. Then put the new subtree on the stack.

The picture below runs the second example. Watch `e`: it waits at the bottom while the whole subtree of `b` is built above it.

<figure data-figure="from-the-right"></figure>

### Why it is correct

Reading any valid expression from the right adds exactly one subtree to the stack and leaves everything below it alone. A single letter clearly does. For `c?t:f`, first `f` adds one, then `t` adds one above it, then `c` replaces the two with one. So the two on top are always the right two, and at the end one tree is left.

The order matters. Take the false branch first and `a?b:c` returns `a, c, b`, not `a, b, c`.

### Write the list

The answer is a list, so walk the tree level by level. A queue, a line where the first in is the first out, holds the nodes still to write. A missing child joins it too, because its `#` has to keep its place.

The picture below writes the list for the third example, where `y` has no children but `z` does.

<figure data-figure="write-list"></figure>

Only the `#` signs at the end are removed. Remove them all and nothing says that `w` and `v` belong to `z`.

### Cost

Each character is read once. Each node joins the stack once and leaves at most once, and joins the queue once. That is O(n) time. The tree, the stack and the queue take O(n) space. There are no nested calls, so a long chain is safe.
