## Check each word against the others

A word belongs in the answer when it is a substring of some other word in the list. The simplest correct method takes each word in turn and checks it against every other word with a substring test. As soon as one host word contains it, the word is kept and the search moves on.

The check must skip the pair where a word is compared with itself. Because the words are distinct, a word can only match a different word, so skipping `i == j` is enough.

Walk through the first example, `words = ["cat", "dog", "catalog", "og"]`:

- "cat" is checked against "dog" (no) and "catalog" (yes, at the start). Keep it.
- "dog" is checked against "cat" (no) and "catalog" (no) and "og" (no). Drop it.
- "catalog" is checked against the other three. None of them contains "catalog". Drop it.
- "og" is checked against "dog" (yes, at the end). Keep it.

The answer is `["cat", "og"]`.

There are at most 100 words of at most 30 letters. Each pair costs a substring test on words of at most 30 letters, so the work is O(n² · L²) in the worst case, where L is 30. That is about nine million letter comparisons at most (100 × 100 pairs, up to 30 × 30 each).
