## Walk the lists with a depth

Adding up the numbers is easy. The hard part is knowing how deep each one is, because the list goes in and comes back out many times.

One way is to look at each number and count the lists around it. In the picture below, that means going up from the number. Compare the 4 with the 1.

<figure data-figure="enclosing"></figure>

Doing this for every number works, but it counts the same lists again and again. The 2 and the 3 sit in the same list, so they must have the same depth. We only need to know the depth once for each list.

And that depth is easy to get. A list inside another list is exactly one deeper. So we walk the outer list at depth 1, and whenever we meet a list, we walk it at one more.

The walk does one of two things with each item:

- **A number:** multiply it by the depth of this walk and add it to the total.
- **A list:** walk it at one more depth, then add the total it hands back.

The function calls itself for each list inside, which is recursion. It follows one list all the way in before it goes on to the next item, so this is a depth-first search.

The picture below runs it on the first example. Watch the outer list when `[2, 3]` ends: its depth is still 1, ready for the 4.

<figure data-figure="walk"></figure>

### Why it's correct

The outer list starts at depth 1, and each step inward adds exactly 1. So every walk has the true depth of its list, and every number in it gets the right weight. Each item is visited once, by the walk of the list that holds it, so no number is missed or added twice. An empty list hands back 0.

### The trap: one depth for everyone

A tempting shortcut is one shared counter that goes up each time we enter a list. It goes wrong when a list ends. The picture below runs it on `[[1], 2]`.

<figure data-figure="shared-depth"></figure>

A shared counter has to go back down whenever a list ends. Passing `depth + 1` into the call avoids this. Each call has its own `depth`, so the outer walk's value never changes.

### Cost

Each item is handled once, whether it is a number or a list. That is O(total items) time, and empty lists count as items too.

The space is for the calls that wait. There is one waiting call for each list around the current one, so it is O(max depth). Here that is at most 50 calls.
