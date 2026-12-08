There is an alphabet of `n` symbols. `freqs[i]` is how many times symbol `i` appears in a message.

Give every symbol a binary code, a non-empty string made of `0` and `1`. The codes must be prefix-free: no code may be the start of another code. For a set of codes, the length of the encoded message in bits is the sum of `freqs[i]` times the length of code `i`. Choose codes that make this total as small as possible.

Return a list of the `n` codes, where position `i` holds the code for symbol `i`. If several sets of codes are optimal, any one of them is accepted.

## Constraints

- `2 <= freqs.length <= 10^5`
- `1 <= freqs[i] <= 10^9`
