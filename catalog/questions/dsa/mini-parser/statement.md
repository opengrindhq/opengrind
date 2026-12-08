A string `s` encodes a nested list of integers. Each piece of the text is one of two things:

- an integer, written in decimal, with an optional minus sign in front; or
- a list, written in square brackets, whose items are separated by commas. A list can hold integers and other lists, and it can be empty.

Parse `s` and return the value it encodes. If `s` is a single integer, return that integer. Otherwise return a list whose items, in order, are the parsed pieces inside the outer brackets. Lists can nest to any depth.

## Constraints

- `1 <= s.length <= 5 * 10^4`
- `s` contains only digits, `[`, `]`, `-` and `,`.
- `s` is a valid encoding of a nested list.
- Integers have no plus sign and no leading zeros.
- Every integer in `s` is between `-10^6` and `10^6`.
