## Match the kept run while scanning

Moving one element is easy to picture. The hard part is that only the last one can be taken, so moving an early element means moving many others first.

### The slow way

We could try every operation from every array we reach, and stop at `desired`. That finds the fewest operations. But `n` different values have `n!` orders, which is over 3 million for only 10 values. We need to count the moves without making them.

### What can stay

Look at two elements that appear in opposite orders in the two arrays. At least one of them has to move. The picture below compares the two choices on the last example.

<figure data-figure="cuts"></figure>

To take an element, we must first take everything after it. So the elements that never move are a stretch from the front of `current`, called a prefix. They also keep their order, so they must appear in that order in `desired`. Other elements may sit between them. A list found inside another this way is called a subsequence.

Every element outside that prefix moves at least once. The picture below shows that once is enough.

<figure data-figure="moves"></figure>

Each element taken goes straight to its final place among those already settled. It also goes in front of the ones still waiting, so the next one is always at the end.

So the answer is the length of `current` minus the longest prefix that is a subsequence of `desired`.

### Find the longest prefix

Read `desired` once, from the left. Keep a count, `kept`, of the elements of `current` found so far. When the value read equals `current[kept]`, add one to `kept`. Watch the element we look for: it changes only on a match.

<figure data-figure="scan"></figure>

Matching at the first chance is safe. A later match leaves less of `desired` for the next elements, never more. This is a greedy choice, one we never need to undo.

### Check the values first

An operation moves a value but never changes it. So both arrays must hold the same values, each the same number of times. If they don't, the answer is -1. The scan can't notice this by itself, as the picture below shows with `current = [1, 2, 3]` and `desired = [1, 2, 4]`.

<figure data-figure="missing"></figure>

Sorting copies of both arrays and comparing them settles it. This also covers arrays of different lengths.

### The tempting mistake

It is easy to look for the most elements that are in the same order in both arrays, wherever they are. That is the longest common subsequence. On `current = [1, 2, 3, 4, 5]` and `desired = [3, 4, 5, 1, 2]`, it keeps 3, 4 and 5 and answers 2. But 1 and 2 can't be taken until 5, 4 and 3 have been. The kept elements must start at the front, so only 1 and 2 stay. The answer is 3.

### Cost

Sorting takes O(n log n) time, and the scan takes O(n). The sorted copies take O(n) space.
