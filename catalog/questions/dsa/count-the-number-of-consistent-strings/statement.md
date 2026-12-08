You are given a string `allowed` whose letters are all different, and a list of words. A word is good when every letter in it also appears in `allowed`. A word that uses even one other letter is not good.

Return how many words in the list are good. If the same word appears more than once, count it each time it appears.

## Constraints

- `1 <= allowed.length <= 26`
- `1 <= words.length <= 10^4`
- `1 <= words[i].length <= 10`
- The letters in `allowed` are distinct.
- `allowed` and every word use only lowercase English letters.
