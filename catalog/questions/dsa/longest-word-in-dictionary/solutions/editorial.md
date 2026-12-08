## Check every prefix

A word is buildable when every shorter prefix of it is also in the list. So for each word, check each prefix against the list. Keep the longest word that passes, and on a tie keep the smaller spelling. This is correct. Each check scans the list, so the work is O(n² · L²) time for n words of at most L letters, and O(1) extra space. At the limit of 1,000 words it still finishes, but it does far more work than the next idea needs.

## Sort, then grow the buildable set

Sorting puts every word after its shorter prefixes. So one pass over the sorted words sees each word after the word it grows from. Keep a set of the buildable words. A word is buildable when it has one letter, or when the word without its last letter is already in the set. Keep the first longest word you see. Because the list is sorted, the first word of a given length is the smallest spelling.

Walk through `["cat", "ca", "c", "cats", "dog", "do"]`. Sorted, it becomes `c, ca, cat, cats, do, dog`.

| Word | Shorter word needed | Buildable? | Best so far |
|---|---|---|---|
| c | none (one letter) | yes | c |
| ca | c | yes | ca |
| cat | ca | yes | cat |
| cats | cat | yes | cats |
| do | d | no | cats |
| dog | do | no | cats |

The answer is `cats`. Sorting takes O(n log n) comparisons, each up to L letters, so the time is O(n log n · L). The set takes O(n · L) space.
