## Collect every substring

Counting places is easy: a string of `n` letters has `n × (n + 1) / 2` pairs of start and end. But the same text can sit at several places, and it must count once.

A set solves that directly, because it keeps equal texts once. Cut out every substring, put it in the set, and return the set's size plus one for the empty substring.

The picture below runs this on `aaba`. Each cell is one substring: its row is the start, its column the end. Watch for the crosses, where the set already holds the text.

<figure data-figure="collect"></figure>

Of the 10 substrings, two are repeats of `a`. That leaves 8, and the empty one makes 9.

This is correct but wasteful. To add `aaba`, we copy four letters, though we had just copied `aab`. There are about n²/2 substrings, and each can be `n` letters long. That is O(n³) time, and up to O(n³) space for the texts. For 1,000 letters, it means copying over 160 million letters.

## Insert every suffix into a trie

`aaba` is `aab` with one more letter. So we should pay for one letter, not four.

To do that, fix the start and let the end move right. The letters from one start to the end of the string are a **suffix**. Every substring is the beginning of some suffix, so walking all the suffixes meets every substring.

Now keep all the suffixes in one tree, with one letter on each node. The path from the root to a node spells one text. Two suffixes that begin with the same text share the same path. This tree is called a trie, or prefix tree.

So a substring is new exactly when its last letter needs a new node. We don't compare texts at all. We count nodes.

The picture below runs this on `aaba`. Each suffix starts again at the root, and each step reads one letter. Watch suffix 1: its `a` walks onto a node that is already there, then `b` leaves the known path.

<figure data-figure="trie"></figure>

The crosses fall on the same two cells as before, but each cell now costs one step. The tree ends with 8 nodes below the root. The root spells the empty substring, so the answer is 9.

### Why the count is right

- **Nothing is missed.** Every substring begins at some start, and that suffix's walk passes through it.
- **Nothing counts twice.** The same text always follows the same path from the root, so it ends on the same node. A node is made once.

A tempting shortcut compares each suffix only with the one before it. On `abab` that returns 11, but the answer is 8. The suffix `ab` repeats the start of `abab`, but it is compared with `bab`. The trie holds all earlier suffixes at once, so the distance between them doesn't matter.

### Cost

Together the suffixes have about n²/2 letters. Each letter takes one lookup among at most 26 branches, so this is O(n²) time. Each letter adds at most one node, so the space is O(n²) too. For 1,000 letters that is at most 500,500 nodes.
