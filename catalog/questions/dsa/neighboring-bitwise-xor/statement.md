A hidden array `original` holds only the bits 0 and 1. It has length `n`. Another array `derived` of the same length was made from it, where each entry is the XOR of two neighbouring bits of `original`. The XOR of two bits is 1 when they differ and 0 when they match.

Treat the array as a ring, so the last bit is a neighbour of the first:

- `derived[i] = original[i] XOR original[i + 1]` for every `i` before the last index.
- `derived[n - 1] = original[n - 1] XOR original[0]`.

Given `derived`, decide whether some array of bits `original` could have produced it. Return `true` if one exists, or `false` if none does.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `derived`.
- Every entry of `derived` is 0 or 1.
