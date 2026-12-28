You get two lists of words, `queries` and `dictionary`. Every word in both lists has the same length and uses only lowercase letters. Either list may contain the same word more than once.

One change replaces one letter of a word with any other letter. A query word is a match when at most two changes can make it equal to some word in `dictionary`. A word that is already in `dictionary` needs no changes, so it is a match too.

<figure data-figure="question"></figure>

Return the query words that match, in the order they appear in `queries`. A query word that appears more than once is returned as many times as it appears. If no word matches, return an empty list.

## Constraints

- `1 <= queries.length <= 100`
- `1 <= dictionary.length <= 100`
- `1 <= n <= 100`, where `n` is the length of every word
- `queries[i].length == n` and `dictionary[j].length == n`
- Every word contains only lowercase English letters
