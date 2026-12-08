## Pattern

Replace a comparison of two segments with a comparison of two running values. Then count the pairs of matching running values, and multiply each pair by the number of ways the middle can be chosen.

## Key insight

XOR cancels itself. Two parts have equal XOR exactly when the running XOR at the two outer ends is equal. The middle cut can go anywhere between the ends, so every matching pair counts several triples.

## Questions that lead there

1. If you XOR both sides of an equation with the same value, what happens to that value?
2. Can you get the XOR of a segment from two running values? Which two?
3. Once the outer ends are fixed, does the middle cut matter for the equal-XOR test?
4. For two matching ends, how many places can the middle cut go?
5. When a value has appeared many times before, how can you add all its pairs without checking each one?

## Traps

- **One split per pair.** Ask: "For two matching ends, how many places can the middle cut go?" Let them run `trap-pairs-only`.
- **Only the closest partner.** Ask: "If a value has appeared three times, how many earlier partners does the last one have?" Let them run `trap-latest-only`.

## Prerequisites

- XOR and its properties: a value XORed with itself is 0.
- Running totals of a sequence, and counting with a hash map.
