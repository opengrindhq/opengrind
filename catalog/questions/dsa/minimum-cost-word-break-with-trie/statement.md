Given a string `s` and a dictionary of words, each word with a cost, split `s` into pieces so that every piece is a dictionary word and the pieces, placed one after another, make exactly `s`. A word can be used more than once.

The cost of a split is the sum of the costs of its pieces.

Return a list of two numbers: the lowest cost of any split of `s`, and the number of splits that reach that lowest cost, taken modulo 1000000007. If `s` cannot be split at all, return `[-1, 0]`.

## Constraints

- `1 <= len(s) <= 2000`
- `1 <= len(words) <= 1000`, and `costs` has the same length as `words`
- `1 <= len(words[i]) <= 20`
- `1 <= costs[i] <= 10000`
- The words are distinct
- Strings may contain any characters
