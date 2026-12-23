You get a string `s` and an integer `k`. One removal deletes `k` equal letters that stand side by side in `s`, and joins the two ends.

Keep making removals until no `k` equal letters stand side by side. Letters that a removal brings together count too.

Return the string that is left. It may be empty. Any order of removals leaves the same string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `2 <= k <= 10^4`
- `s` holds only lowercase English letters.
