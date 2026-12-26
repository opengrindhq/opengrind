You are given a string `allowed`, whose letters are all different, and a list of words, `words`. A word is **good** when every one of its letters also appears in `allowed`. One letter that isn't in `allowed` is enough to make a word not good.

Return how many words in the list are good.

<figure data-figure="question"></figure>

A word may use the same letter many times, and it doesn't have to use every allowed letter. If the same word appears more than once in the list, count it each time.

## Constraints

- `1 <= allowed.length <= 26`
- `1 <= words.length <= 10^4`
- `1 <= words[i].length <= 10`
- The letters in `allowed` are distinct.
- `allowed` and every word use only lowercase English letters.
