A message uses `n` different symbols. `freqs[i]` is how many times symbol `i` appears in it.

Give every symbol a binary code: a non-empty string of `0`s and `1`s. No code may be the start of another code, so `0` and `01` can't be used together. Codes may have different lengths.

Writing the message with these codes takes `freqs[i]` times the length of code `i` bits, added up over all symbols. Choose codes that make this total as small as possible.

<figure data-figure="question"></figure>

Return a list of the `n` codes, where position `i` holds the code for symbol `i`. If several sets of codes reach the smallest total, return any one of them.

## Constraints

- `2 <= freqs.length <= 10^5`
- `1 <= freqs[i] <= 10^9`
