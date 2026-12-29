You get a string `s`, a group size `k` and a letter `fill`. Cut `s` from front to back into groups of exactly `k` letters.

If the last group has fewer than `k` letters, add copies of `fill` to its end until it has `k`. If every group is already full, add nothing. `k` can be larger than the length of `s`.

Return the groups in order, as a list of strings.

The picture shows the fourth example. The orange boxes are copies of the fill letter.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `1 <= k <= 100`
- `s` consists of lowercase English letters only.
- `fill` is a lowercase English letter.
