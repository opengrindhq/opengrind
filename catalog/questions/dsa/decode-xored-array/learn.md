## Pattern

Prefix reconstruction through an invertible binary operation (XOR involution).

## Key insight

XOR cancels itself out: `x ^ y = z` directly means `y = x ^ z`. Starting with the seed element `arr[0]`, each subsequent value is directly computed from the element immediately before it and the transition delta.

## Questions that lead there

1. If you know `x` and you know `x ^ y`, how do you recover `y`?
2. Which element of the original array do you know unconditionally?
3. How does knowing `arr[0]` unlock `arr[1]`? How does that generalize to `arr[i + 1]`?

## Traps

- **Reusing the first element throughout.** XORing every delta with the first element rather than the previous element fails `two-step-cascade`.
- **Ignoring the initial value.** Computing running XORs starting from 0 rather than the first element fails `first-nonzero-trap`.
- **Off-by-one in array length.** Forgetting that the output array has length one greater than the encoded input fails `min-size-zero`.

## Prerequisites

- Properties of bitwise XOR: identity (`x ^ 0 = x`), involution (`x ^ x = 0`), and invertibility.
- Iterating through an array to accumulate state.
