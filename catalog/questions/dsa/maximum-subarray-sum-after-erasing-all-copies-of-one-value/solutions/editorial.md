## Delete each value and rerun the plain method

Deleting a value does two things at once. It takes numbers away, and it brings the numbers on each side together. So the best block after a deletion may be one that didn't exist before.

For one fixed array, the best block needs a single pass. Keep the best sum ending at the current element: carry on from the last one, or start fresh here. This is Kadane's algorithm.

The simplest way is to run that pass on every array we could end up with. First the array as it is, then the array without each different value.

The picture below does this on the first example. Watch the middle row close up when the copies go.

<figure data-figure="rerun"></figure>

It is correct, because every allowed choice is tried. But with 100,000 different values it makes 100,000 passes over almost the same array. That is about 10 billion steps: O(n × d) time for d different values, and O(n) space.

Each deletion touches only a few positions. We want to redo only the work that depends on them.

## Segment tree over positions with point updates

Cut an array in half. Its best block lies in the left half, lies in the right half, or crosses the middle. A crossing block ends the left half and starts the right one. So four numbers are enough to describe a stretch:

- **Total:** the sum of everything in it.
- **Prefix:** the best sum starting at its left edge.
- **Suffix:** the best sum ending at its right edge.
- **Best:** the best sum anywhere in it.

Two neighbouring stretches join into one with a few additions. Keep joining, and we get a tree whose top node describes the whole array. This is a segment tree.

The picture below builds one for the last example. Watch the top node, where the crossing block wins.

<figure data-figure="build"></figure>

### Delete by leaving a gap

Now delete a value without moving anything. Turn each of its positions into a gap: total 0, and −∞ for the other three. The total of 0 lets a block pass over the gap at no cost. The −∞ stops a block from starting, ending or lying wholly there.

Only the nodes above a gap change, so only they are joined again. When every copy is a gap, the top node holds the best sum for that deletion. Then put the copies back and try the next value.

The picture below tries every value this way. Watch the 5 and the 4 meet once both copies of -3 are gone.

<figure data-figure="gaps"></figure>

### Why it's correct

Gaps add nothing, so a block that runs over them has the same sum as the closed-up block. Every sum still counts at least one real element. If a deletion would empty the array, the top node reads −∞, and it can never be the answer.

The −∞ matters. Suppose a gap holds four zeros instead. Then on `[-4, -2, -7]` an empty block scores 0, but the answer is -2.

Cutting the array at the deleted copies is the other common slip. On `[6, -2, 6, -2, 9]` it finds 17, but the 6, 6 and 9 join up to make 21.

### Cost

Building joins each node once, which is O(n). Each position becomes a gap once and is put back once. Each time, only the nodes above it are joined again, at most 17 for 100,000 elements. So the total is O(n log n) time, about 3.4 million joins in place of 10 billion steps. The tree and the lists of positions take O(n) space.
