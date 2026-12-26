A hidden array `original` holds `n` bits, each 0 or 1. Another array, `derived`, of the same length was made from it. Each entry of `derived` is the XOR of two neighbouring bits of `original`: 1 when they differ and 0 when they match.

The bits form a ring, so the last bit is a neighbour of the first:

- `derived[i] = original[i] XOR original[i + 1]` for every `i` before the last index.
- `derived[n - 1] = original[n - 1] XOR original[0]`.

<figure data-figure="question"></figure>

Given `derived`, decide whether some array of bits `original` could have produced it. Return `true` if one exists, or `false` if none does.

When `n` is 1, the only bit is its own neighbour, so `derived[0] = original[0] XOR original[0]`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `derived`.
- Every entry of `derived` is 0 or 1.
