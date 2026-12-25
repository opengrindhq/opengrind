You have a list `words` and a string `pref`. A word counts when its first letters are exactly `pref`. A word that equals `pref` counts too. If `pref` appears only further into the word, the word does not count.

Return how many words in the list count. The same word can be in the list more than once, and each copy is counted. If no word counts, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length, pref.length <= 100`
- `words[i]` and `pref` consist of lowercase English letters.
- A word can be shorter than `pref`.
