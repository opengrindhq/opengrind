You are given a list of words. A word is buildable when every prefix of it is also in the list. A prefix here means the first few letters of the word, from one letter up to the word without its last letter. So the word "stone" is buildable only if "s", "st", "sto" and "ston" are all in the list too.

Return the longest buildable word. If several buildable words share the longest length, return the one that comes first alphabetically. If no word is buildable, return an empty string.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 30`
- Each word is made only of lowercase English letters.
