A hidden sequence has `n + 1` integers. You know its step sizes: `differences` has `n` values, and `differences[i]` is the hidden value at position `i + 1` minus the hidden value at position `i`.

<figure data-figure="question"></figure>

You also know a range from `lower` to `upper`, both included. Every value in the hidden sequence must fall inside that range.

Count how many different hidden sequences fit. Two sequences are different when at least one value differs. If none fit, return 0.

## Constraints

- `1 <= differences.length <= 10^5`
- `-10^5 <= differences[i] <= 10^5`
- `-10^5 <= lower <= upper <= 10^5`
