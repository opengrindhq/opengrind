## Add to each bottom item right away

Push and pop touch only the top of the stack. An increment is the hard call: it can change every item at once.

The plainest way is to do exactly that. Keep the items in a list with the bottom item first. An increment walks up from the bottom and adds `val` to `k` items, or to all of them when there are fewer. A pop then returns the top item as it is.

The picture below walks the third example, one call at a time. Watch how many items each increment changes.

<figure data-figure="change-all"></figure>

It is correct, because the list always holds the real values. Push and pop take constant time. An increment costs O(min(k, n)) on a stack of `n` items. With 1000 items and 1000 increments, that is up to a million additions. It fits these limits, but most of that work is done long before anyone reads the items.

## Store one pending amount per item, and carry it down on pop

A pop reads one item, the top one. So the other items don't need to be up to date yet. They only need their amounts by the time they reach the top.

An increment always covers one unbroken block that starts at the bottom. To describe the block, it is enough to mark its highest item. So keep a second stack, `extra`, with one entry for each item. The number in `extra[i]` is owed to the item at position `i` and to every item below it.

- **Increment** adds `val` to the entry of the highest item it reaches, at position `min(k, n) - 1`. On an empty stack it does nothing.
- **Push** adds the item with an entry of 0. Earlier increments don't reach it.
- **Pop** returns the item plus its entry. Then it adds that entry to the one below, if there is one.

The picture below runs the same calls. Watch `extra` during the pops: the amounts meet and add up on their way down.

<figure data-figure="owed"></figure>

Leaving an amount unpaid until someone needs it is called a lazy update.

### Why the top item is always right

An item is owed its own entry and every entry above it. When an item is popped, its entry moves down one place. So the items below are owed exactly as much as before.

When an item reaches the top, nothing is left above it. Everything it is still owed sits in its own entry. One addition gives its real value.

The easy mistake is to use the entry and then throw it away. The picture below shows it on another test, where all three items are owed 5.

<figure data-figure="thrown-away"></figure>

The first pop is right, so the mistake is easy to miss. Always test an increment with at least two pops after it.

### Cost

Every call changes a fixed number of entries, so each is O(1) time, whatever `k` is. The two stacks hold at most `max_size` numbers each, so the space is O(max_size).
