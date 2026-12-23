## Try every choice

When two letters differ, one of them has to go. But you can't tell which one the rest of the words will need.

So start with the plain way, and try both. Read the two words from the front:

- If the next letters are the same, keep both. That is free, so move on in both words.
- If they differ, one step is needed. Delete the letter of `word1`, or delete the letter of `word2`. Each leaves the same question on shorter endings of the words, called tails. Take the smaller answer, plus one.
- If one word runs out, the letters left in the other have nothing to match. Delete them all.

The picture below makes `at` and `it` equal. Each box is one call. Each line says which word loses a letter, or that both letters are kept. Watch for the two orange boxes marked `1, 1`.

<figure data-figure="both-ways"></figure>

This is correct, because it tries both deletions wherever the letters differ. Keeping a match never loses either. Say a plan deletes one of the two equal letters, and pairs the other with a later copy. It could pair the two front letters instead and delete the later copy, for the same count. A plan that deletes both takes two steps more than keeping them.

But deleting `a` then `i` leaves the same tails as deleting `i` then `a`, and both are solved from scratch. In longer words these repeats pile up. With words of `n` and `m` letters, the time grows up to O(2^(n + m)). The space is O(n + m), for the calls still open.

## Fill a table of tail answers

Only the two positions matter, not the deletions that led there. So there are few different questions, and each needs solving once.

Keep the answers in a table. The cell `steps[i][j]` is the fewest steps to make `word1` from letter `i` on equal to `word2` from letter `j` on. It follows the same rules:

- If one tail is empty, the cell is the number of letters left in the other.
- If `word1[i]` and `word2[j]` are the same, copy the cell one down and one right.
- If they differ, take the smaller of the cell below and the cell to the right, plus one. The cell below deletes from `word1`. The cell to the right deletes from `word2`.

Every cell reads only cells below it or to its right. So fill the table from the bottom right corner back to the top left, and each cell it needs is ready. This is called dynamic programming.

The picture below fills the table for `ab` and `bab`, one cell a step. Watch the blue cell, which is where each value comes from.

<figure data-figure="table"></figure>

The top left cell covers both whole words, so it is the answer: 1.

### The traps

The last step shows why you can't always delete from the same word. In `ab` and `bab`, `a` and `b` differ at once. Deleting the `a` leaves 2 more steps. Deleting the `b` leaves none. Code that always skips a letter of `word1` returns 3 here.

Comparing how often each letter appears ignores the order. `ab` and `ba` hold the same letters, so that gives 0. The answer is 2.

### The cost

There are `(n + 1) × (m + 1)` cells, and each takes constant work. That is O(n · m) time and O(n · m) space.

The letters kept are a longest common subsequence: the most letters both words share, in order. If there are `L` of them, the answer is `n + m - 2 × L`, because each kept letter saves one deletion in each word.
