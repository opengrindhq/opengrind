## Walk each subtree

Counting the different labels in one subtree is easy. Walk it, put every label in a set, and report the set's size. A set keeps one copy of each value, so repeats don't matter.

The picture below does this for each query of the first example. Watch the row that counts the nodes walked.

<figure data-figure="every-walk"></figure>

Counting nodes instead of labels is the first trap. On the test `repeated-labels-trap`, the root's subtree has five nodes but only 2 different labels.

This approach is correct, but it forgets everything between queries. Picture one long chain of 100,000 nodes, with 100,000 queries. A query near the top walks almost the whole chain, every time. That is O(n) time per query, or O(n × q) for `q` queries. The space is O(n).

## Euler tour and a sorted sweep

**If every subtree were one stretch of a row, all the queries could be answered in one pass along that row.**

### Turn each subtree into a stretch

Walk the tree depth-first: finish everything below a node before going anywhere else. Number the nodes in the order the walk reaches them. This numbering is called an Euler tour.

<figure data-figure="numbering"></figure>

A subtree starts at its top node's position, `tin`. It ends at the last position given before the walk leaves it, `tout`. The code keeps its own stack instead of using recursion, because a chain of 100,000 nodes would overflow the call stack.

### Keep the latest copy of each label

Now each query asks how many different labels a stretch holds. The repeats are what make this hard. We need to count exactly one copy of each label.

Take the queries in the order their stretches end, and read the labels from left to right. When a label comes back, forget its older copy. Every stretch still to be answered ends here or later. If it holds the older copy, it holds the new one too.

<figure data-figure="sweep"></figure>

So at the end of a stretch, each label inside it has exactly one green cell inside it. Counting green cells counts different labels.

The order matters. By the end of the sweep, label 2 has only its copy at position 3. Node 2's stretch, positions 1 to 2, would lose it and count 1 instead of 2.

### Count the green cells fast

A stretch can be long, so we can't look at every cell. Put a 1 at each green cell and a 0 everywhere else. We need to change one cell, and to add up all the cells as far as some position.

A Fenwick tree does both in O(log n) time. It is a row of stored sums, each covering a few positions side by side. First, watch what moving a copy costs.

<figure data-figure="move-a-copy"></figure>

Now count a stretch. Add up everything as far as its end, then take away everything before its start.

<figure data-figure="count-a-stretch"></figure>

Sum `k` ends at the `k`th position. It covers as many positions as the lowest set bit of `k`, which the code writes as `k & -k`. A change moves up by that amount from sum to sum, and a read moves down by it.

### Why it's correct

Look at any label in a stretch, at the moment the sweep reaches the stretch's end. Its latest copy so far can't be past the end, and it can't be before the copy inside the stretch. So it is inside, and it counts once. A label that isn't in the stretch has no copy there to count.

Forgetting to take out the older copy counts cells, not labels. On `star-same`, where every label is 5, the root would get 5 instead of 1.

### Cost

The walk takes O(n) time. Each position changes at most two cells, and each query reads two totals, at O(log n) each. Sorting the queries takes O(q log q). Together that is O((n + q) log (n + q)) time. The space is O(n + q).
