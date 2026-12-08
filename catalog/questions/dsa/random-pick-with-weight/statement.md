You are given a list `w` of positive whole numbers. Index `i` has weight `w[i]`.

Build a class `Solution`. Its constructor takes `w`. Its method `pick_index()` returns one index from `0` to `len(w) - 1`, chosen at random, so that index `i` comes back with probability `w[i] / (w[0] + w[1] + ... + w[len(w) - 1])`.

For example, with `w = [2, 6]`, index `0` should come back one time in four and index `1` three times in four, over many calls.

Each call returns a single index. Answers are random, so any sequence of indexes that follows these probabilities is a correct answer. The judge only checks that every answer is a valid index and that, over many calls, each index comes back about as often as its weight predicts.

## Constraints

- `1 <= w.length <= 10^4`
- `1 <= w[i] <= 10^5`
- `pick_index` is called at most `10^4` times.
