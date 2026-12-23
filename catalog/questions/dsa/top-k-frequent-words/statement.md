You are given a list of words and an integer `k`. Return the `k` different words that appear most often in the list.

Put the most frequent word first. When two words appear equally often, the one that comes first in alphabetical order goes first. A word that is the start of another, such as `a` and `ab`, comes before it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 500`
- `1 <= words[i].length <= 10`
- Each `words[i]` is made of lowercase English letters, and words may repeat.
- `1 <= k <=` the number of different words in `words`
