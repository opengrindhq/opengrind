## Pattern

Even parity decomposition into fixed-size independent blocks.

## Key insight

Every valid partition has even-length substrings, meaning boundaries only fall at even indices. Thus, characters at (2i, 2i + 1) are never separated by a boundary and must always be equal. Any beautiful string can be formed from length-2 identical blocks, so minimizing changes reduces to counting mismatched pairs at even indices.

## Questions that lead there

1. What is the smallest possible even length a valid substring can have?
2. If a substring has length 4 with all identical characters, can it be split into two substrings of length 2?
3. In any valid partition, where can boundaries between substrings occur? Can a boundary ever fall at an odd index?
4. What does that imply about the pair of characters at indices 2i and 2i + 1?
5. Does fixing one mismatched pair affect any other pair?

## Traps

- **Assuming all identical characters.** Thinking the entire string must become all 0s or all 1s overestimates changes. Test: `two-blocks-no-change`.
- **Shifted parity.** Checking pairs at odd indices instead of even indices misaligns block boundaries. Test: `shifted-pairs-trap`.
- **Skipping the last pair.** A loop bound that stops one pair early misses everything in a length-2 string. Test: `min-length-mismatch`.
- **Overlapping pairs.** Counting every index where `s[i] != s[i + 1]`, not only the even ones, counts one mismatch twice. Test: `four-mismatch-blocks`.

## Prerequisites

- String indexing and step traversal.
- Parity arguments (even and odd lengths).
