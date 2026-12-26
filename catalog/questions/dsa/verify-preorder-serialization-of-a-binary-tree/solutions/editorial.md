## Collapse leaves until one place is left

The string has no brackets to show where a branch ends. But one part of the tree is easy to spot: a leaf. It is a value with two `#` right after it.

Replace those three items with a single `#`. The leaf becomes an empty spot, and the rest of the tree stays the same. So the shorter list is valid exactly when the longer one is. Keep going until nothing can be replaced.

The picture below does this on the fourth example. In the tree, watch each cut turn a parent into the next leaf.

<figure data-figure="collapse"></figure>

If one `#` is left, the string was a whole tree. If the passes stop with more, it was not. A valid listing longer than one item always holds a leaf, so it can never get stuck. The next picture shows the third example stopping with two items.

<figure data-figure="collapse-stuck"></figure>

Going back to the front matters. When `3` and `6` are gone, `8` becomes a leaf, and it stands before both of them. A single scan has already passed it.

Each pass reads up to the whole list and removes one node. A listing of 5,000 items can need about 2,500 passes. That is O(n²) time, and O(n) space for the list.

## Count the waiting places

All that rescanning finds out one thing: does every item have a place in the tree, and does every place get an item? We can keep track of that as we read.

Think of the tree as places to fill. At the start one place waits, for the root. Every item fills one place. A value also opens two new places, for its children. A `#` opens none.

Preorder fixes which place comes next, so we never have to ask where an item goes. **We only need to know how many places are waiting.** That is one number.

The picture below reads the fourth example. Watch the orange boxes: each step fills one, and each value adds two.

<figure data-figure="fill-places"></figure>

The count reaches zero on the last item, so the string is exactly one tree.

### Two ways to fail

An item can arrive when no place is waiting. The tree is already whole, and nothing read later can open a place in it. The picture below shows this on `1,#,#,2,#`.

<figure data-figure="no-place-left"></figure>

This is why we check before every item, and not only at the end. Without that check, the `2` would lift the count from 0 to 1. The last `#` would bring it back to 0, and we would wrongly answer true.

The string can also end while places still wait. The second example does.

<figure data-figure="places-left"></figure>

If neither happens, every item had a place and every place got an item. That is what a full listing means, so the answer is true.

### Cost

Each item takes constant work, so this is O(n) time. The count is a single number. The code also splits the string into items, which takes O(n) space. Reading the characters in place would bring that down to O(1).
