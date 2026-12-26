You are given a list of words, `words`. Two words are anagrams when they use the same letters, each the same number of times, in any order. Two equal words are anagrams too.

Remove any word that is an anagram of the word directly before it. A removal gives the next word a new word before it. Keep going until no word is an anagram of the word directly before it.

Return the words that are left, in their original order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 10`
- `words[i]` has only lowercase English letters.
