You get a list of words and a list of phrases. Each phrase is itself a list of words.

Two words are anagrams when one can be made by rearranging the letters of the other, so they use the same letters the same number of times. A word is an anagram of itself.

For one phrase, look at its words one at a time. For each phrase word, choose one entry from the `words` list that is an anagram of it. Entries are counted by position, so a word that appears three times in the list gives three separate choices. The choices for different phrase words do not affect each other.

The number of ways to build one phrase is the number of ways to make all of its choices. A phrase word with no anagram in the list gives zero ways for that phrase.

Return the total number of ways over all phrases, modulo 1000000007.

## Constraints
- `1 <= words.length <= 10^5`
- every word in `words` and in `phrases` has 1 to 10 lowercase English letters
- `1 <= phrases.length <= 10^4`
- every phrase has 1 to 10 words
