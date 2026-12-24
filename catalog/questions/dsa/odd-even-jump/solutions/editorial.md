## Scan for every jump

A single jump is easy to follow. The hard part is that a start is good or bad because of the whole walk after it, and the kind of jump changes at every step.

The simplest way is to make every walk. For each start, look at every later index to find where the jump lands. An odd jump takes the smallest value that is at least the current one. An even jump takes the largest value that is at most it. Repeat until the walk reaches the last index, or no later value fits.

The picture below walks every start of the fourth example. Watch the grid: blue is an odd jump and orange is an even one.

<figure data-figure="walks"></figure>

Column 3 is blue twice. Start 0 and start 3 both need the odd jump from index 3, and each looks for it again.

### Cost

A walk only moves forward, so it makes at most `n - 1` jumps. Each jump reads up to `n` values, and there are `n` starts. That is O(n³) time. The notes on one walk take O(n) space. It is correct, but far too slow for 20,000 values.

## Right to left, with a sorted list of values

What happens after an index depends on only two things: the index, and whether the next jump is odd or even. How the walk got there doesn't matter. So each index has two questions to answer, and each can be answered once.

### Find where the jumps land

Take the indices from right to left, and keep the values already met in sorted order. Now place the current value among them. The value just above it is where the odd jump lands. The value just below is where the even jump lands. An equal value is the best landing for both.

Each value in the list keeps the smallest index that holds it. The picture below builds the list. Watch what happens when the second 50 arrives.

<figure data-figure="landings"></figure>

Binary search finds each place without reading the whole list.

### Fill in the answers

`can_odd[i]` says whether a walk about to make an odd jump from `i` reaches the end. `can_even[i]` says the same for an even jump. Both are true at the last index.

An even jump follows an odd one. So `can_odd[i]` copies `can_even` at the index where the odd jump lands. In the same way, `can_even[i]` copies `can_odd` where the even jump lands. With no jump, the answer is false.

Every jump goes right, so filling from right to left means the answer to copy is always ready. Building answers from smaller finished ones like this is dynamic programming. In the picture below, follow one colour: where the jump lands, the answer in the other row there, and its copy.

<figure data-figure="fill"></figure>

The first jump is always odd, so the answer is the number of trues in `can_odd`.

### Why the tie matters

The rule sends a jump to the smallest index among equal values. We walk from right to left, so the index at hand is always smaller than the one stored. Overwriting it is enough.

Keeping the old index breaks the answer. On `arr = [3, 5, 5, 1]`, index 0 must land on the first 5, and from there the walk is stuck at the second 5. Landing on the second 5 instead would reach the end and count one start too many.

### Cost

Each index does two searches in the sorted values, O(log n) each. In C++ and Java the values sit in a balanced tree, so inserting is O(log n) too. The whole pass is O(n log n) time and O(n) space.

Python and JavaScript have no such tree built in, so they keep a sorted array. An insert there shifts the values after it, up to `n` of them. For 20,000 values the shifts are fast enough.
