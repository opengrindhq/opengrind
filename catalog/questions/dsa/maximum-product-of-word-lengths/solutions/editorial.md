## Compare every pair of words

Any two words from different positions are a candidate pair. For each pair, build the set of letters in each word and check whether the two sets overlap. If they don't, the score is the product of the two lengths. Keep the best score seen, starting from 0.

This is correct. With 1,000 words there are close to 500,000 pairs, and each pair rebuilds letter sets that can be 1,000 letters long. That is O(n² × L) time, where L is the longest word, and O(L) space.

## Store each word's letters as bits

A word can only use 26 letters, so we can record its letters as one 26-bit number. Bit 0 stands for `a`, bit 1 for `b`, and so on. Build that number once per word. Two words share no letter exactly when the bitwise AND of their numbers is zero, because zero means no bit is set in both.

The pair check is now one operation, and the scoring rule is unchanged.

Walk through example 2, `["sun", "moon", "star"]`. The letter sets are sun = {n, s, u}, moon = {m, n, o}, and star = {a, r, s, t}.

| Pair | Shared letters | Disjoint? | Score |
|---|---|---|---|
| sun, moon | n | no | none |
| sun, star | s | no | none |
| moon, star | none | yes | 4 × 4 = 16 |

The best score is 16. Time is O(n² + N), where N is the total number of letters: building the numbers reads each letter once, and the pair loop makes n(n − 1) / 2 checks. Space is O(n) for the numbers.
