You are given a list `words` of lowercase words. Two words are anagrams when one can be made from the other by rearranging all of its letters, so they need the same letters the same number of times. A word is an anagram of an identical copy of itself.

Sweep through the list and throw out any word that is an anagram of the word sitting directly before it in the current list. Each throw-out can change what sits next to what, so keep sweeping until no word is left that matches its predecessor.

Return the list of words that survive, in their original order.

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 10`
- Each `words[i]` contains only lowercase English letters.
