You are given a list of words and a number `k`. Find the `k` words that appear most often in the list.

Return those words ordered from most frequent to least frequent. When two words appear equally often, put the one that comes first in alphabetical (dictionary) order before the other; a word that is a prefix of another comes first. The answer is therefore always exactly one list.

## Constraints

- `1 <= words.length <= 500`
- `1 <= words[i].length <= 10`
- Each `words[i]` is made of lowercase English letters.
- `1 <= k <= the number of distinct words in words`
