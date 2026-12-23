## Relabel the whole set on every union

A union names two elements, but it joins everything already with them. So the hard part is all the elements the call doesn't name.

The simplest way is to give every element a label that names its set. Two elements share a set when their labels are equal, so `find` compares two cells. A union has to rename one of the sets, or part of it would be left behind.

The picture below runs the fourth example. Watch which labels each union changes.

<figure data-figure="relabel"></figure>

It is correct, because the elements of a set always carry the same label. But the labels don't say where a set's elements are. So every joining union reads all `n` labels. Up to `n - 1` unions can join something, and with 10,000 elements that is about 100 million reads.

A join costs O(n) and a `find` costs O(1). The labels take O(n) space.

## Parent links with rank, size and path shortening

The renaming is slow because each element holds its set's name itself. Let it hold a link instead: each element points at a parent in its set. One element per set is its own parent. That is the root, and it stands for the whole set.

To name an element's set, climb the links to the root. **To join two sets, change one link: point one root at the other.** Everything under the moved root now climbs to the new one, with nothing renamed.

The link that moves has to be a root's. The picture below shows what goes wrong when a union moves the element itself.

<figure data-figure="lost-link"></figure>

### Which root goes under the other

Every link on the way up costs a step, so the trees should stay shallow. Two rules do that, and each needs one number at the root.

- **By rank:** the root with the lower rank goes under the other. Rank is a ceiling on the longest climb in the tree. It starts at 0. Hanging a lower rank under a higher one keeps the ceiling true, so rank goes up by one only on a tie.
- **By size:** the root of the smaller set goes under the other. An element gets one link further from its root only when its set at least doubles.

The picture below runs both on the same example. Watch the arrows: a union adds one at most, however many elements it joins. The last call also shortens a path, which comes next.

<figure data-figure="forest"></figure>

### Shorten the path while climbing

A climb passes elements that all lead to the same root. So the code moves each one it stops at up to its grandparent, then jumps there. This is called path halving, a form of path compression.

The picture below asks for the same deep element three times.

<figure data-figure="climb"></figure>

The whole structure is called union-find, or a disjoint set union.

### Why it is correct

Joining roots moves a whole set at once, so nobody is left behind. Moving an element to its grandparent keeps it under the same root. So two elements reach one root exactly when unions have joined their sets.

Three near-misses each fail a test:

- **Comparing parents instead of roots.** On `direct-parent-trap`, the parents of 1 and 3 are 0 and 2, though both climb to 0.
- **Moving the element instead of its root.** On `overwritten-link-trap`, 0 loses its link to 1, as the picture showed.
- **Climbing once instead of looping.** On `deep-climb`, one jump to a grandparent stops at 4, not at the root 0.

### Cost

With one of the two rules and path halving, a call takes O(α(n)) time, averaged over all the calls. α is the inverse Ackermann function, which stays below 5 for any input that fits in a computer. If calls mix the two rules, a rank can fall behind the height of its tree. The answers stay right, and halving alone still keeps the average at O(log n). The three lists take O(n) space.
