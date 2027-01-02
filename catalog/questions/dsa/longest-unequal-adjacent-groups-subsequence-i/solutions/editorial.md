Skipping a word brings two others side by side. So each choice seems to depend on the choices before it, and it is hard to see which words to give up.

## Best pick ending at each word

Every pick ends at some word. So work out, for each word, the longest pick that ends there.

A word can follow any earlier word from the other group. Look back at all of them, take the longest pick that ends at one, and add one. Call that length `best`. If no earlier word is in the other group, `best` is 1.

We must return words, not a length. So `before` remembers the position of the word we extended, or -1 when there was none.

The picture below fills both rows for the fourth example. Watch the green cells: they belong to the words the purple one can follow.

<figure data-figure="ending-here"></figure>

The largest `best` is 3, at "bay". Follow `before` back from there: bay, fog, sky. Turn the words round and we have the answer.

This is dynamic programming: each answer is built from smaller answers already stored. It is correct, because every allowed last step is tried.

Each word looks back at all the words before it. That is O(n²) time, and the two rows take O(n) space. With at most 100 words it is fast enough. But most of that looking back tells us nothing new.

## Take the first word of each run

Look at the groups in the fourth example: 0, 0, 1, 1, 1, 0. Neighbouring words with equal groups form a run. Here there are three runs.

A pick can hold at most one word from a run. Suppose it held two. Everything between them in the list has the same group, so nothing could separate them, and the pick would break the rule.

<figure data-figure="cut-into-runs"></figure>

So three runs allow at most three words. Can we always reach that limit? Yes: take the first word of every run. Neighbouring runs have different groups, so the words we take always alternate.

We don't need to find the runs ahead of time. The first word starts one. After that, a word starts a new run exactly when its group differs from the group just before it in the list.

The picture below makes that check for each word. Watch the crossed-out words: each one is in a run that has already given its word.

<figure data-figure="take-changes"></figure>

This is a greedy algorithm: it takes a word as soon as it can, and never changes its mind.

### Why it is safe

No pick can have more words than there are runs. Ours has exactly one word per run, so no pick is longer. Another word from the same run would do just as well, which is why several answers can tie.

The trap is comparing each word with the first word's group instead of its neighbour's. With words x, y, z and groups 0, 1, 1, that takes all three. But y and z are both in group 1 and sit next to each other. The longest pick has two words.

### Cost

Each word is compared once with the one before it, so this is O(n) time. Besides the answer, which can hold all `n` words, it stores only a few values.
