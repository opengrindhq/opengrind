## Copy the values and close in from both ends

A list reads the same both ways when the first value equals the last, the second equals the second-last, and so on. But a singly linked list has links one way only. From the last node, there is no way back.

An array can be read from either end. So walk the list once and copy its values into an array, `values`. Put `left` on the first and `right` on the last. Compare the two, move both one place in, and repeat until they meet or pass each other.

The picture below runs this on the test `inner-mismatch`. Watch the second pair: the two ends match, and the list still isn't a palindrome.

<figure data-figure="copy"></figure>

A middle value with no partner needs no check, because it is its own mirror.

This takes O(n) time. The array holds all n values, so it is O(n) extra space. The question asks for constant space.

## Reverse the second half and compare

The array gave us one thing: a way to walk from the last value towards the middle. The list can give us the same if the links in its back half point the other way. Turning a link needs no new nodes.

That takes three steps, each a single walk. The pictures run them on the fourth example, 2, 5, 9, 5, 2.

**1. Find the middle.** We don't know how long the list is. So `slow` follows one link a pass and `fast` follows two. When `fast` can't go on, `slow` has gone half as far. This is called fast and slow pointers.

<figure data-figure="middle"></figure>

With an even count, `fast` runs off the end instead. Then `slow` stops on the second of the two middle nodes, as the test `mirror-even` shows.

<figure data-figure="middle-even"></figure>

**2. Turn the back half.** From `slow` to the end, point each node at the one before it. Turning a link loses the way forward, so the code first saves the next node in `nxt`.

<figure data-figure="turn"></figure>

**3. Walk in from both ends.** `left` starts at `head`, and `right` on the old last node, where `prev` stopped. Both follow their links inwards and compare values. Watch how both ends now lead to the middle.

<figure data-figure="meet"></figure>

If a pair differs, the answer is `false` at once. This is `inner-mismatch` again, with the same two pairs the array compared.

<figure data-figure="differ"></figure>

### Why it is correct

The turned half lists the last node, then the second-last, back to where `slow` stopped. So the k-th pass compares the k-th value with the k-th from the end. The back half covers every such pair, and an odd list's middle node is compared with itself.

The loop runs until `right` is nothing, not `left`. With an even count, the front walk has one more node than the back walk. The last front node still links to the second middle node. A loop that waits for `left` would read past the end of the back walk.

### Two traps

Comparing only the two ends says `true` for `inner-mismatch`, 1, 2, 3, 3, 1. The answer is `false`.

Comparing the halves without turning the second one fails on `mirror-even`, 7, 4, 4, 7. It compares 7, 4 with 4, 7 and says `false`, but the list is a palindrome.

### Cost

Finding the middle, turning the links and comparing each take about n / 2 passes. That is O(n) time. Only a few pointers are kept, so it is O(1) extra space.

The list is left with its back half turned. If the caller still needs it, turn that half round once more before returning.
