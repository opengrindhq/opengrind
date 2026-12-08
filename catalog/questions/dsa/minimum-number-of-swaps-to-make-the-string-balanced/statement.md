You get a string `s` made only of `[` and `]`. It has the same number of each, so its length is even.

A string is balanced when it is empty, or it splits into two balanced strings one after the other, or it is a balanced string wrapped in one `[` and one `]`.

You may swap the characters at any two positions, as many times as you like. Return the fewest swaps that make `s` balanced.

## Constraints

- `2 <= s.length <= 10^6`
- `s.length` is even.
- `s` contains only `[` and `]`, with equally many of each.
