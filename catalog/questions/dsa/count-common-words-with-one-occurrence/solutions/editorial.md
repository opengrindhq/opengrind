## Count each list, then check the words that appear once

A word counts only when it appears exactly once in `words1` and exactly once in `words2`. That needs a count from each list. Count every word in `words1`, then count every word in `words2`. Then go through the words from `words1` and count those whose count is 1 in both lists.

Counting with a hash map gives one pass per list, so the time is O(n + m) for list lengths n and m, and the space is O(n + m) for the two counts. With lists of at most 1000 words, this is quick.

A set would not do. A set forgets how many times a word appears, so a word that repeats in one list would still look like a match.

Walk through the second example, `words1 = ["cup", "plate", "fork"]` and `words2 = ["plate", "bowl", "cup"]`:

| Word | Count in `words1` | Count in `words2` | Counts? |
|---|---|---|---|
| cup | 1 | 1 | yes |
| plate | 1 | 1 | yes |
| fork | 1 | 0 | no |

The word `bowl` appears only in `words2`, so it is never checked. The answer is 2.
