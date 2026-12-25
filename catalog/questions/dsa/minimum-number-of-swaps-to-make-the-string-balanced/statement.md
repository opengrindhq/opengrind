You are given a string `s` made only of square brackets, `[` and `]`, with as many of one as of the other.

The string is balanced when the brackets pair up: each `[` pairs with one `]` somewhere after it, and every bracket is in exactly one pair.

In one swap you pick any two positions and exchange their characters. They don't have to be next to each other.

<figure data-figure="question"></figure>

Return the fewest swaps that make `s` balanced. If it is balanced already, return `0`.

## Constraints

- `2 <= s.length <= 10^6`
- `s.length` is even.
- `s[i]` is `[` or `]`, with equally many of each.
