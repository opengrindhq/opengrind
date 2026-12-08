## Walk both words in step

The answer is built one position at a time. At position `i`, take `word1[i]` if it exists, then `word2[i]` if it exists. The loop runs as far as the longer word, so a word that has run out is simply skipped at the end. Those skipped positions are the leftover letters, so they are added in order without any extra step.

The answer is built from both words in one pass, so the time is O(n + m) and the output takes O(n + m) space, where n and m are the two lengths.

Here is the walk through a small example, `word1 = "cat"` and `word2 = "dog"`:

| Position | word1 letter | word2 letter | Answer so far |
|---|---|---|---|
| 0 | c | d | cd |
| 1 | a | o | cdao |
| 2 | t | g | cdaotg |

Both words have three letters, so nothing is left over. Now take `word1 = "stone"` and `word2 = "ab"`. The loop runs to position 4. Positions 0 and 1 add `s`, `a`, `t`, `b`. At positions 2, 3 and 4 only `word1` still has a letter, so `o`, `n` and `e` are added. The result is `satbone`.

The loop never reads past the end of either word, so no special case is needed for the leftovers.
