You are given a string `s` made of lowercase and uppercase English letters. Rearrange all its letters into a new string:

- Lowercase and uppercase letters take turns, starting with a lowercase letter.
- The lowercase letters appear in alphabetical order, and so do the uppercase letters.
- When one case runs out, the letters left in the other case go at the end, still in order.

If `s` has letters of only one case, the result is those letters in alphabetical order. Letters can repeat, and every copy is kept.

<figure data-figure="question"></figure>

Return the new string.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only English letters, lowercase and uppercase.
