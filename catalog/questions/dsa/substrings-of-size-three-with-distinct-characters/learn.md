## Pattern

Fixed-size sliding window with constant-time character validation.

## Key insight

Because the target substring length is fixed at exactly three, verifying whether all characters in a window are unique requires only three direct inequality comparisons. Storing frequencies in a hash map is unnecessary.

## Questions that lead there

1. How many three-character substrings exist in a string of length n?
2. For a fixed window size of 3, how many pair comparisons are needed to confirm all characters are distinct?
3. What edge case occurs if the input string has length less than 3?
4. Does an identical substring appearing at two different positions count once or twice?

## Traps

- **Checking only consecutive pairs.** In a 3-character window `s[i ... i+2]`, the first and third characters must also differ; checking only `s[i] != s[i+1]` and `s[i+1] != s[i+2]` falsely accepts palindromes like "aba", failing `palindrome-sandwich`.
- **Deduplicating identical windows.** The problem counts occurrences rather than distinct string values; storing windows in a set fails `repeated-valid-windows`.
- **Short strings.** A string with fewer than 3 characters has no 3-character substrings and must yield 0, tested by `two-chars`.

## Prerequisites

- String traversal and 0-based indexing.
- Direct inequality comparisons.
