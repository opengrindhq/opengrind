You are given a text `s` and a list of words `words`. Every word in the list has the same length, and a word may appear more than once.

A joined run is any string made by putting all the words together end to end, in some order, with each word used exactly as many times as it appears in the list.

Return the start index of every place in `s` where a joined run begins. The indices can come back in any order. If there are none, return an empty list.

## Constraints

- `1 <= s.length <= 10^4`
- `1 <= words.length <= 5000`
- `1 <= words[i].length <= 30`
- `s` and every word in `words` contain only lowercase English letters.
