You get two lists of words, `queries` and `dictionary`. Every word in both lists has the same length and uses only lowercase letters.

One change replaces one letter of a word with any other letter. A query word is a match when, after at most two changes, it equals some word in `dictionary`.

Return the query words that are matches, in the order they appear in `queries`. Keep every occurrence, so a repeated query word appears in the answer once for each occurrence that matches.

## Constraints

- `1 <= queries.length <= 100`
- `1 <= dictionary.length <= 100`
- `1 <= n <= 100`, where `n` is the length of every word
- `queries[i].length == n` and `dictionary[j].length == n`
- Every word contains only lowercase English letters
