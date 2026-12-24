## Count sequences by recursion

A sequence can be any length and use a number again and again, so there is no fixed set of loops to write. But every sequence starts somewhere.

Pick a first number `x`. What is left to make is `remaining - x`, and that is the same question again. So the count for a total is the counts for what each first number leaves, added up. When nothing is left, one whole sequence is finished, and it counts 1.

The picture below uses the last example, 2, 3 and 5 with a target of 7. Each line takes a number away. Each green circle is one finished sequence, and each red one is a total that no number fits. Watch for 2 + 2 + 3 and 2 + 3 + 2: they get a green circle each.

<figure data-figure="first-number"></figure>

This is correct, because every number that fits is tried in every place. Two different sequences part at some line, so none is counted twice.

It is also slow. It finds the sequences one at a time, and there can be billions. For 1 and 2 with a target of 40, there are 165,580,141. In the worst case, when every number up to the target is in the list, there are about 2^target calls, and each one loops over all `n` numbers. So the time is O(n * 2^target). The recursion goes up to `target` calls deep, so it takes O(target) space.

## Keep a count for every total

In the last step of that picture, the total 2 has been worked out three times. But the number of sequences that make 2 is always the same, however we got there. So count each total once and keep it.

Let `ways[t]` be the number of sequences that add up to `t`. Every total only needs smaller ones, so we can fill the boxes from left to right.

Watch the arrows in the picture below, on the first example. A box gets one arrow for each number that fits. The arrow comes from the box that number leaves, and brings that box's whole count.

<figure data-figure="boxes"></figure>

Solving each smaller question once and reusing its answer is dynamic programming.

### Why it counts each sequence once

Group the sequences for a total by their first number. Every sequence is in exactly one group. The group for `x` has as many sequences as the box for `total - x`, because the rest can be any sequence that makes that much. So adding the boxes misses nothing and counts nothing twice.

Two details matter. `ways[0]` must be 1, for the empty sequence. With 0 there, every box stays 0.

The other detail is the order of the loops. Totals go outside and numbers inside. The picture below swaps them, on `nums = [1, 2]` and `target = 3`.

<figure data-figure="loops-swapped"></figure>

It returns 2, but the answer is 3. The swapped loops count each set of numbers once, whatever its order. That answers a different question.

### Cost

There are `target` boxes to fill, and each tries all `n` numbers. That is O(n · target) time and O(target) space. It no longer matters how many sequences there are.

A box that never leads to the target can hold a count far larger than the answer. In C++ and Java, that count may wrap around. No harm is done, because the answer never reads it. Any box the answer does read holds a count no larger than the answer.
