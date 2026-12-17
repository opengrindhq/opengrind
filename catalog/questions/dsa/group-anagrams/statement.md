You are given a list of words, `strs`. Two words are anagrams when they use the same letters, each the same number of times, in any order.

Put all the words that are anagrams of each other into one group, and return the list of groups.

<figure data-figure="question"></figure>

- A word with no anagram in the list is a group on its own.
- A word can appear more than once. Keep every copy, all in the same group.
- A word can be empty (`""`). Empty words are anagrams of each other.
- The groups can come in any order, and so can the words inside a group.

## Constraints

- `1 <= strs.length <= 10^4`
- `0 <= strs[i].length <= 100`
- `strs[i]` has only lowercase English letters.
