## Check every pair of words

An earlier word has to match a later one in two places at once, at the start and at the end. And any earlier word might be the one that fits.

The simplest way is to check them all. Take each pair of words, earlier one first. Does the later word start with the earlier one? Does it end with it? Count the pair when both hold.

The picture below does this for `ab`, `a`, `abab` and `abab`.

<figure data-figure="every-pair"></figure>

Look at `a` and `abab`. The start fits and the end doesn't, so the pair fails. On `["a", "ab"]`, a check of the start alone returns 1, but the answer is 0.

This is correct, but slow. With 100,000 words there are about 5 billion pairs. For `n` words of at most `L` letters, it takes O(n² × L) time and O(1) space. We also compared the same letters again for the second `abab`.

## Trie of letter pairs

The start check reads letters from the front. The end check reads letters from the back. We can do both together.

Read a word from both ends at once. The first step takes the first and last letter. The second step takes the next letter in from each end. Each step is one pair of letters.

<figure data-figure="both-ends"></figure>

So the question gets simpler. An earlier word counts exactly when its steps are the first steps of the later word. Two checks have become one.

Words with the same first steps can now share them. Put each word into a tree, with one node for each step. A tree that shares the starts of words like this is called a trie. On each node, keep a count of the words that stop there.

Now walk each word down the tree. At every node, add its count to the total. When the word ends, add one to the count of its last node. In the picture below, watch the total go up when a walk passes a node where a word stopped.

<figure data-figure="walk"></figure>

The last `abab` met `ab` after two steps and the other `abab` after four. It never looked at `a`, which is on another branch.

### Why it's correct

After `k` steps, the walk has read the first `k` letters and the last `k` letters of the word. An earlier word of length `k` that stops at this node took the same steps. So its letters match those first `k` letters and also those last `k`. A word on any other branch differs in some step, so it fails at the start or at the end.

Each word is counted after its own walk. So it never pairs with itself, and only earlier words are ever found.

Three mistakes break this:

- **Adding only at the first stop.** One walk can pass several. On `["a", "aa", "aaa", "aaaa"]` this returns 3, but the answer is 6.
- **Marking a stop with yes or no.** Equal words stop at the same node, and each one makes its own pair. On `["q", "q", "q"]` a yes or no gives 2, and the answer is 3.
- **Stopping at the middle.** An earlier word may be longer than half of the later one. If every word stops after half its steps, `["ba", "aba", "bab", "abba", "a", "ba"]` returns 2, because `aba` seems to fit `abba`. The answer is 1.

### Cost

Each letter of the list is one step, and a step is one map look-up. With `S` letters in all, that is O(S) time. A step adds at most one node, so the space is O(S).

The total needs a 64-bit integer. With 100,000 copies of one letter, it is 4,999,950,000.
