## Measure every pair

Check every position of `word1` against every position of `word2`. The answer is the smallest gap. This is correct, but with up to 30,000 words there can be a huge number of pairs. O(n²) time, O(1) space.

## One pass with the most recent positions

Walk the list once. Keep the latest index where `word1` appeared and the latest index where `word2` appeared. When you reach either word, update its index, and if both indexes are known, measure the gap between them.

Only the most recent occurrence of the other word can give the closest gap from here on, because any older occurrence is farther away. So nothing is missed. O(n) time, O(1) space.

Walkthrough on `words = ["practice", "makes", "perfect", "coding", "makes"]`, with `word1` = `coding` and `word2` = `practice`:

| Index | Word | Latest `coding` | Latest `practice` | Gap | Best |
|---|---|---|---|---|---|
| 0 | practice | none | 0 | none | none |
| 1 | makes | none | 0 | none | none |
| 2 | perfect | none | 0 | none | none |
| 3 | coding | 3 | 0 | 3 | 3 |
| 4 | makes | 3 | 0 | none | 3 |

The answer is 3.
