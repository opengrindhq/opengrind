## Check every group

There are at most 16 words, so there are at most 2 to the power 16 groups. For each group, join its words and check whether any letter repeats. If none does, the group's length is a candidate. The total work is the number of groups times the length of the joined text, so O(2ⁿ · L) time, where L is the total number of letters, and O(L) space.

## Search with letter flags

Throw away every word that repeats a letter inside itself. Those can never be used. For each remaining word, record its letters as a set of flags, one per letter of the alphabet, and its length.

Now search the words in order. At each word, either take it or skip it. Taking it is allowed only when its flags share nothing with the flags already taken. When it is taken, add its flags to the taken set and its length to the total. Every total reached this way is a candidate, and the best one wins.

Two words that share a letter can never be taken together, so a clash cuts off every group that contains both. The worst case is still about 2 to the power n, but the cuts make it much smaller in practice, and the memory is O(n) for the recursion.

Walkthrough on `arr = ["pot", "tip", "lamp"]`:

- Take `pot` (3). Then `tip` clashes on t and p, and `lamp` clashes on p. The best here is 3.
- Skip `pot` and take `tip` (3). Then `lamp` clashes on p. The best here is 3.
- Skip both and take `lamp` (4). No word is left, so the best here is 4.
- Skip everything: 0.

The answer is 4.
