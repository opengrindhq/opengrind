## Check every pair

A pair is two positions `i` and `j` with `i` less than `j`. For each pair, the later word must both start and end with the earlier word. If it does, the pair counts.

The limits are small: at most 50 words, each at most 10 letters. That gives at most 1225 pairs, and each check looks at 10 letters at most. Checking every pair is the right method here, and nothing faster is needed. The time is O(n^2 * L) for n words of length at most L, and the space is O(1).

Walkthrough on `["ab", "abab", "ba", "aba"]`:

| Pair | Earlier word | Later word | Starts with it | Ends with it | Counts |
|---|---|---|---|---|---|
| (0, 1) | ab | abab | yes | yes | yes |
| (0, 2) | ab | ba | no | no | no |
| (0, 3) | ab | aba | yes | no | no |
| (1, 2) | abab | ba | no | no | no |
| (1, 3) | abab | aba | no | no | no |
| (2, 3) | ba | aba | no | yes | no |

Only the first pair counts, so the answer is 1.
