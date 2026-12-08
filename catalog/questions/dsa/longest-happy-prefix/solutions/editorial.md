## Compare every length

Try each length from the longest possible, one less than the whole string, down to one. For each length, compare the prefix with the suffix of the same length, one letter at a time. The first length that matches is the answer, and if none match the answer is empty.

This is correct. The cost is that the same letters get compared again and again across lengths, and a string such as a run of `a`s ending in `b` makes every length fail only at the very end. That is O(n²) time and O(1) space, too slow for 100,000 letters.

## Track the longest match as you go

Walk the string once and keep `best[i]`, the length of the longest happy prefix of the first `i + 1` letters. Start with `best[0] = 0`.

To find `best[i]`, take the match that ended at `i − 1`, of length `k`. If the letter at `i` continues it, the match grows to `k + 1`. If not, fall back to `best[k − 1]`, the next shorter match that is already known, and try again. When no match is left, the length is 0.

On `abcab`, the values are:

| Position | Letter | Match length | Happy prefix |
|---|---|---|---|
| 0 | a | 0 | none |
| 1 | b | 0 | none |
| 2 | c | 0 | none |
| 3 | a | 1 | a |
| 4 | b | 2 | ab |

The answer is the prefix of length `best[4] = 2`, which is `ab`.

Every fallback moves to a shorter match, and a match can only grow by one per letter, so the work is O(n) time and O(n) space.
