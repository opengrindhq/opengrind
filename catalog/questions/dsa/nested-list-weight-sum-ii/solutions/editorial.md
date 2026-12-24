## Walk the levels, keeping a running sum

The weights run upside down. An integer's weight depends on how far below it the deepest item is, and we haven't seen that item yet when we start at the top.

The direct way is to walk the whole list twice. The first walk finds the deepest item. The second multiplies each integer by its weight.

<figure data-figure="two-walks"></figure>

That is correct, and both walks are linear, so it is not slow. But we can get the weights without knowing the largest depth at all.

Multiplying by 3 is the same as adding three times. So let us add each integer once at its own depth, and once more at every depth below it. The picture below writes those additions out for the fourth example. Watch how many times the 2 is written.

<figure data-figure="rows-counted"></figure>

**An integer at depth `d` is written once for each depth from `d` to the deepest, and that count is its weight.** The input's depth sets the number of rows by itself.

We don't have to write the old integers again. Each row's sum is the sum above it plus the new integers. So two variables are enough:

- `unweighted` is the sum of every integer read so far. It is never reset.
- `total` is the sum of the rows so far.

`level` holds the items at one depth. We read them all: an integer goes into `unweighted`, and a list is opened, so its items go into `below`. Then we add `unweighted` to `total`, and `below` becomes the next `level`.

<figure data-figure="one-walk"></figure>

Reading a structure one level at a time like this is a breadth-first search. The sum carried from row to row is a running sum.

### Why it's correct

Every item one depth down sits in a list of the current level. So `below` is the whole next depth, and no item is missed.

An integer enters `unweighted` at its own depth and never leaves. The loop adds `unweighted` once per depth, down to the deepest item. So the integer is counted `D - d + 1` times. A negative integer is taken away that many times, in the same way.

### The trap: an empty list at the bottom

It is tempting to stop when no integers are left. The picture below shows why that is wrong.

<figure data-figure="empty-bottom"></figure>

So the loop runs while `level` has any item, not while it has an integer. The same trap waits in the two-walk version, if its first walk looks only at integers.

### Cost

Each item is read once, so the time is O(n), where `n` counts the integers and the lists together.

We hold one level and the one below it. That is O(w) space, where `w` is the most items at any one depth.
