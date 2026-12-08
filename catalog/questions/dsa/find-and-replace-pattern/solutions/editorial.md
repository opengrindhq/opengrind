## Compare every pair of positions

A word has the same shape as the pattern when any two positions agree in the pattern exactly when they agree in the word. Two positions that hold the same pattern letter must hold the same word letter, and two positions with different pattern letters must hold different word letters. Checking every pair of positions tests both rules.

With at most 20 letters and 50 words, that is at most 190 pairs per word. The work is O(words × length²) time and O(1) extra space. At these limits it is fast enough.

## Two maps walked together

Walk the word and the pattern side by side. Keep one map from each pattern letter to the word letter it has met. Keep a second map from each word letter back to the pattern letter it belongs to. The first time a letter appears, record its partner. Every later meeting must agree with both records. One clash means the word does not match.

Take `pattern = "pqp"` and the word `"tot"`:

| Position | Pattern letter | Word letter | Pattern → word | Word → pattern | Result |
|---|---|---|---|---|---|
| 0 | p | t | p → t | t → p | fine |
| 1 | q | o | q → o | o → q | fine |
| 2 | p | t | p → t (as before) | t → p (as before) | fine |

Every position agrees, so `"tot"` matches. The word `"cab"` fails at position 2: `p` already means `c`, but here it meets `b`.

The work is O(words × length) time, and the maps hold at most one entry per letter, so O(length) space.
