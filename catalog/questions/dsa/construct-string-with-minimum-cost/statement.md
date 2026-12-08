You are given a string `target`, a list of strings `words`, and a list of integers `costs`. The two lists have the same length, and `costs[i]` is the price of `words[i]`.

Start with an empty string `s`. You may repeat the following step any number of times, including zero. Pick an index `i` and append `words[i]` to `s`. The step costs `costs[i]`. The same word may be picked again as often as you like.

Return the smallest total cost that makes `s` equal to `target`. If `target` cannot be built this way, return `-1`.

## Constraints

- `1 <= target.length <= 5 * 10^4`
- `1 <= words.length == costs.length <= 5 * 10^4`
- `1 <= words[i].length <= target.length`
- The total length of all the words is at most `5 * 10^4`.
- `target` and every word use only lowercase English letters.
- `1 <= costs[i] <= 10^4`
