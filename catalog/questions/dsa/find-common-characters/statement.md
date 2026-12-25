You are given a list of lowercase words, `words`. Return every letter that all the words contain, as a list of one-letter strings.

Repeated letters count. If every word has at least two copies of a letter, that letter goes in the answer twice. In general, a letter appears as many times as it does in the word with the fewest copies of it.

You may return the letters in any order. If no letter is in every word, return an empty list.

The picture shows the words of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 100`
- Every word contains only lowercase English letters.
- The same word may appear more than once.
