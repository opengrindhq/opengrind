## Try every set of deletions

One deletion can look useless on its own and still be the right one. Take `aabba` with two deletions. Deleting either `b` alone only brings the length from 5 to 4. Delete both, and the three `a`'s meet as `a3`, length 2.

So we can't judge one letter at a time. The safe way is to try every set of at most `k` deletions, encode what is left, and keep the shortest.

The picture below does this on the first example, `abaaa` with one deletion. Watch for the strings that come up again, in orange.

<figure data-figure="every-set"></figure>

Nothing is skipped, so the answer is right. But `n` letters have up to 2^n sets of deletions, and each takes O(n) to encode. That is O(2^n · n) time and O(n) space, hopeless for 100 letters.

## Best answer for each position and deletions left

Read the string from the front and ask only about the first letter. There are two choices.

- **It goes.** That spends one deletion.
- **It stays, and starts a run.** The run can go on past other letters by deleting them. We choose where it ends.

Either way, what remains is the same question on a shorter string, with fewer or as many deletions. The picture below shows every choice for the first letter of `abaaa`. Orange is the run, and blue is the rest.

<figure data-figure="first-letter"></figure>

The blue part needs only two facts: where it starts, and how many deletions are left. How we got there doesn't matter. So let `best[i][left]` be the shortest encoded length from place `i` on, with at most `left` deletions. Work out each one once and keep it. This is dynamic programming.

Every choice leads to a later start. So fill the grid from the last letter back, and the blue cell is always ready. In the picture below, the blue cell holds the length of the blue letters. Watch the step that drops the `b`, where keeping it would cost more.

<figure data-figure="fill"></figure>

For one cell, walk `j` from `i` to the end. A letter equal to `s[i]` joins the run. Any other letter spends a deletion, and the walk stops when none are left. At each `j`, add the run's cost to `best[j + 1][left - diff]`, where `diff` is the deletions spent so far.

### Why nothing is missed

Take the best way to delete. Its first letter is either deleted or kept, and we try both. If it is kept, its run ends somewhere, and we try every end. The rest is then solved as well as it can be, because its cell is final.

The run never skips a copy of its own letter. If a copy should go, as in `zzzzzzzzzz` with one deletion, delete it from the front of the run instead. The text left is the same.

That is why dropping the first letter must be a choice of its own. On `abbb` with one deletion, code that always keeps it returns 3. Dropping the `a` leaves `b3`, length 2.

The cost of a run changes only with its digits. One letter costs 1, two to nine cost 2, ten to 99 cost 3, and 100 costs 4.

### Cost

There are about `n × (k + 1)` cells, and each looks at up to `n` ends. That is O(n² · k) time, under a million steps here, and O(n · k) space for the grid.
