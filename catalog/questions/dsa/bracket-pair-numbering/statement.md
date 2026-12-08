You are given a string `s` made only of round brackets, `(` and `)`. The string is balanced: every opening bracket has exactly one matching closing bracket after it, and the pairs are nested or side by side.

Give every bracket a number. The two brackets of a matching pair get the same number. Number the pairs in the order of their opening brackets: the pair that opens first gets 1, the next pair to open gets 2, and so on.

Return a list with one number per character of `s`, in string order.

## Constraints

- `2 <= len(s) <= 10^5`
- `s` is balanced: it has equal numbers of `(` and `)`, and no prefix has more `)` than `(`
