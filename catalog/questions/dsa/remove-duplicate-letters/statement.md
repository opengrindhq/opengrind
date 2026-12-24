You are given a string `s` of lowercase letters. Letters may repeat. Remove letters until each different letter in `s` appears exactly once. The letters you keep stay in their original order.

Often more than one result is possible. Return the one that comes first in dictionary order. All the results are equally long, so the first place where two of them differ decides: the one with the earlier letter there comes first.

<figure data-figure="question"></figure>

If no letter repeats, there is nothing to remove, and the answer is `s` itself.

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only lowercase English letters.
