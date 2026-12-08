## Compare each query with each word

For each query, work out its count of the smallest letter. Then go through every word, work out its count the same way, and count the words with a bigger count.

This is correct. Each count takes time proportional to the string's length, and every query is compared with every word, so the total is O(Q × W × L) time, where L is the longest string. The same word's count is worked out again for every query, which is the waste.

## Tally the counts once

Work out the count for each word once, and count how many words have each value. Strings are at most 10 letters long, so the counts run from 1 to 10 and a tally of 12 slots is enough.

Next, build a running total from the top: for each value k, the number of words with a count greater than k is the number of words with a count greater than k + 1, plus the tally at k + 1. Each query then works out its own count and reads the total. That is O(total length + Q) time.

Walk through the second example, query xxyz and words xy, xxx, xxxxyz and wwv:

| Word | Smallest letter | Count |
|---|---|---|
| xy | x | 1 |
| xxx | x | 3 |
| xxxxyz | x | 4 |
| wwv | v | 1 |

The tally is 2 at value 1 (xy and wwv), 1 at value 3 and 1 at value 4. Going down from 10, the number of words bigger than 2 is 2 (the words with 3 and 4). The query xxyz has count 2, so the answer is 2.
