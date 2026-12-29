You are given a string `s`, a list of `words`, and a list of `costs`. Using `words[i]` once costs `costs[i]`.

Split `s` into pieces so that every piece is one of the words. The pieces, in order, must make exactly `s`, with no letter left over. A word can be used more than once.

The cost of a split is the sum of the costs of its pieces.

<figure data-figure="question"></figure>

Return a list of two numbers:

- the lowest cost of any split of `s`
- how many different splits have that lowest cost, modulo 1,000,000,007

If `s` can't be split into the words, return `[-1, 0]`.

## Constraints

- `1 <= len(s) <= 2000`
- `1 <= len(words) <= 1000`
- `len(costs) == len(words)`
- `1 <= len(words[i]) <= 20`
- `1 <= costs[i] <= 10000`
- The words are all different.
- The strings may contain any characters.
