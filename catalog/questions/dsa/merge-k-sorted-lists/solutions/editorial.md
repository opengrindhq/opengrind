## Fold the lists in one at a time

Merging two sorted lists is easy. With `k` of them, the question is which two to merge, and when.

Start with two. The smallest value left is always at the front of one list or the other. So compare the two fronts, take the smaller, and step on in that list. When one list runs out, link on whatever is left of the other.

The picture below merges two lists that both start with 2. Watch the pointers: no node behind a front is ever looked at. When the fronts are equal, either may go first.

<figure data-figure="two-lists"></figure>

For `k` lists, keep one result that starts empty. Merge the first list into it, then the second, and so on. The result is sorted after every merge, so it is right at the end.

The picture below folds in eight short lists, one of them empty. Each row is the whole result after one more list. Follow the 2 at the front. It is in its final place from the start, yet six merges walk past it.

<figure data-figure="fold"></figure>

That is the waste: the result keeps growing, and each merge may walk all of it again. With `N` values in total, the time is O(k * N). For 10,000 lists of one value each, that can be about 50 million steps. The space is O(1), because only links change.

## Merge in rounds of pairs

A node is walked once for every merge it takes part in. So keep each node out of most of the merges.

Put the lists in a row and merge them in neighbouring pairs: first with second, third with fourth, and so on. That is one round. Each node took part in one merge at most, and about half as many lists are left. Repeat until one list remains.

The picture below takes the same eight lists. Each level of the tree is one round. Follow the 2 again: it climbs three levels, so it is walked three times, not six.

<figure data-figure="pairs"></figure>

Halving is what makes this fast. Twice as many lists adds only one more round. For 10,000 lists it takes 14 rounds, so at most 140,000 steps.

### Why it is correct

Every merge takes two sorted lists and gives one sorted list with all their nodes. So after each round, the lists that remain are sorted and together hold every node. When one list remains, it is the answer.

The trap is an odd number of lists. The last one has no partner, and it must move to the next round as it is. Leave it out and its values vanish. On `[[1, 5], [2, 6], [0, 3]]`, that mistake loses the 0 and the 3.

Empty lists do no harm. Merging with an empty list gives the other list back.

### Cost

There are about log k rounds, and each walks every node once at most. So the time is O(N log k). The space is O(k), for the row of list heads.

### The other way: a min-heap

You can also build the answer in one pass. The next value is always the smallest of the `k` fronts. A min-heap, a structure that hands back its smallest item quickly, can hold those fronts. Take the smallest, link it, and put the next node of its list in. Each of the `N` nodes costs O(log k), so the time and space match the rounds. It suits lists that arrive as streams, because it needs only the front of each.
