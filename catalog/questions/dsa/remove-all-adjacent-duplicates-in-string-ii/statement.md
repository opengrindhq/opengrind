You get a string `s` and a number `k`. One removal takes `k` equal letters that sit next to each other in `s`, deletes them, and joins the two sides together. Keep making removals until no `k` equal letters sit next to each other.

Return the string that is left. Any order of removals leads to the same final string.

## Constraints

- `1 <= s.length <= 10^5`
- `2 <= k <= 10^4`
- `s` holds only lowercase English letters.
