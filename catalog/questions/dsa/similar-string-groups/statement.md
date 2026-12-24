You get a list of words, `strs`. All the words have the same length and hold the same letters, only in a different order.

Two words are *friends* when they are the same word, or when swapping the letters at two different positions of one gives the other. The same word can appear in the list more than once.

Friends belong to the same group, and so do friends of friends, however long the chain. So if `A` and `B` are friends, and `B` and `C` are friends, all three are in one group, even when `A` and `C` are not friends themselves.

Return the number of groups.

<figure data-figure="question"></figure>

## Constraints

- `1 <= strs.length <= 300`
- `1 <= strs[i].length <= 300`
- `strs[i]` contains lowercase letters only.
- Every word has the same length and is an anagram of every other word.
