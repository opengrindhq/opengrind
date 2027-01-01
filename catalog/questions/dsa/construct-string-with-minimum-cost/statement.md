You are given a string `target`, a list of strings `words`, and a list of integers `costs`. The two lists have the same length, and `costs[i]` is the price of `words[i]`.

Start with an empty string `s`. In one step, pick an index `i`, append `words[i]` to the end of `s`, and pay `costs[i]`. You may take any number of steps, and pick the same index again.

Return the smallest total cost that makes `s` equal to `target`. If no steps can build `target`, return `-1`.

The same word may be in `words` more than once, at different prices.

<figure data-figure="question"></figure>

## Constraints

- `1 <= target.length <= 5 * 10^4`
- `1 <= words.length == costs.length <= 5 * 10^4`
- `1 <= words[i].length <= target.length`
- The total length of all the words is at most `5 * 10^4`.
- `target` and every word use only lowercase English letters.
- `1 <= costs[i] <= 10^4`
