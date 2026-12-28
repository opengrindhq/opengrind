## Position map

A dependency names two items, but not where they are. In a long sequence, they could be anywhere.

The simplest check searches. For each dependency, scan the sequence until you have met both items, and see which came first. With 100,000 items and 100,000 dependencies, that can reach 10 billion steps for one sequence.

Every scan reads the same sequence again. So read it once, and note where each item sits. Then a dependency needs no search: look up two positions and compare them.

### First, note the positions

Keep a list `pos` with one place for each item. It starts at -1, which means "not seen yet". When we read item `item` at position `i`, we set `pos[item] = i`.

This pass also answers the first half of the question: is every item here exactly once? Two checks are enough. The sequence must have `n` entries, and no item may already have a position when we reach it. With `n` entries and no repeat, all `n` items must be there.

The picture below reads the fourth example. Watch row 1: item 2 turns up when it already has a position.

<figure data-figure="positions"></figure>

### Then, compare

Now take the dependencies one at a time. `[a, b]` holds when `pos[a] < pos[b]`. Draw it as an arrow from `a` to `b` over the sequence, and the arrow must point right.

The picture below checks the two rows that passed the first test. Watch the last step, where an arrow points left.

<figure data-figure="compare"></figure>

One broken dependency is enough to reject a sequence, so we stop there. If none is broken, the sequence meets every rule in the statement, so it is valid.

A valid sequence is called a topological order. But we never need to build one, and comparing with one we built would be wrong. A dependency list often allows several valid orders: the first example accepts three of its four sequences.

### The traps

It is tempting to skip a dependency when one of its items isn't in the sequence. The picture below runs that version on the same example.

<figure data-figure="skipped"></figure>

An item that is missing can't break a dependency, so the check never notices. Every item must be there before the comparisons mean anything.

The other trap is `[1, 1]`, an item that must come before itself. Its two positions are equal. Testing only for `pos[a] > pos[b]` lets it pass, so reject on `pos[a] >= pos[b]`.

A cycle needs no special code. If 0 must come before 1 and 1 before 0, one of the two arrows points left in any sequence.

### Cost

Each sequence takes one pass over its entries and one over the dependencies. For `k` sequences, `n` items and `m` dependencies, that is O(k × (n + m)) time. With at most 10 sequences, it is about 2 million steps. The positions take O(n) space, because each sequence starts a new list and needs only its own.
