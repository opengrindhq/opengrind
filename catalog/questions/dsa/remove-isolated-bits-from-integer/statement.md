Given a non-negative integer `n`, look at its binary digits. Position 0 is the lowest bit, the rightmost digit. Leading zeros are not part of the number. A 1 bit is isolated when the bit just above it and the bit just below it are both 0. Remove every isolated 1 bit and return the resulting integer.

The highest 1 bit and the lowest bit (position 0) are never removed, even when their neighbors are 0. Every bit is judged against the original number, so removing one bit never changes whether another bit counts as isolated.

## Constraints

- `0 <= n <= 10^9`
