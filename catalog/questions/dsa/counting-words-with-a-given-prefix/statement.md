You have a list `words` of lowercase strings and a lowercase string `pref`. Count the words in the list that have `pref` as their leading part. A word counts when its first letters are exactly `pref`, so a word that equals `pref` also counts. Letters in the middle or at the end of a word do not count.

Return that count.

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length, pref.length <= 100`
- `words[i]` and `pref` consist of lowercase English letters.
