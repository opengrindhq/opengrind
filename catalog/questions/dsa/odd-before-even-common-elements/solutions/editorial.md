## Merge the sorted lists, then regroup

A value can match only once for each copy the other list holds. So we need every common value, the right number of times, and then in a new order.

The plain way takes each node of `list1` and looks through all of `list2` for an equal node that isn't used yet. It is correct. But two lists of 100,000 nodes can need 10 billion comparisons, which is O(n × m) time. It also ignores the most useful fact we have: both lists are sorted.

### The smaller front value has no partner

Look at the first node of each list in the first example: 1 and 2. Everything in `list2` is 2 or more, so the 1 can't match anything. We can drop it after one comparison.

That works at every step. Put `a` on the front of `list1` and `b` on the front of `list2`, and compare them.

1. If the values differ, drop the smaller one and move past it.
2. If they are equal, keep the value and move past both nodes.
3. Stop when either list runs out.

The picture below runs this on the first example. When a value is crossed out, look at the blue values: they are all the other list has left, and every one is bigger.

<figure data-figure="walk"></figure>

This is the merge step of merge sort, keeping only the matches. Walking two lists with one position in each is called two pointers.

### The trap: move both after a match

It is tempting to move only `a` after a match and let the next comparison sort out `b`. The next picture does that on the lists `2, 2` and `2, 5`.

<figure data-figure="one-side"></figure>

The single 2 of `list2` is matched twice. The hidden test `repeat-in-first-trap` catches this.

Moving both uses up one node from each list, so each match is a real pair. In the fourth example, `list1` has three 2s and `list2` has two. Watch the third 2 in the picture below.

<figure data-figure="repeats"></figure>

The pairs stop when the list with fewer copies runs out of them. That is `min(a, b)` copies, with no counting.

### Odd values first

The kept values are already in order, but odd and even are mixed. Sorting again isn't needed. Read them twice: the first pass links the odd values, and the second links the even ones.

<figure data-figure="regroup"></figure>

Each pass reads from left to right, so each group stays in order. The spare node `dummy` means the first link is made like any other. The answer starts at `dummy.next`. If nothing was kept, that is an empty list.

### Why nothing is missed

A value is dropped only when everything left in the other list is bigger. So no possible match is ever thrown away. When one list runs out, the rest of the other has nothing to pair with.

### Cost

Every step moves past at least one node, so the walk takes at most `n + m` steps. The two passes read the `k` kept values twice, and `k` is never more than the shorter list. That is O(n + m) time. The kept values and the new list take O(k) space.
