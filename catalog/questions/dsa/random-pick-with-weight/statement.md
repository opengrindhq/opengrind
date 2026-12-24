You are given a list `w` of positive whole numbers, where `w[i]` is the weight of index `i`.

Build a class `Solution`:

- The constructor takes `w`.
- `pick_index()` returns a random index of `w`. Index `i` must come back with probability `w[i]` divided by the sum of all the weights.

For example, with `w = [2, 6]`, index `0` should come back one time in four and index `1` three times in four, over many calls.

The picture shows the weights and calls of the third example.

<figure data-figure="question"></figure>

The answers are random, so yours may differ from the ones shown. The judge checks that every answer is a valid index. Over many calls, it also checks that each index comes back about as often as its weight says.

## Constraints

- `1 <= w.length <= 10^4`
- `1 <= w[i] <= 10^5`
- `pick_index` is called at most `10^4` times.
- Weights may repeat, and they come in any order.
