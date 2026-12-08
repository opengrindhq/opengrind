## Pattern

Subsequence partitioning based on a restricted alphabet.

## Key insight

A subsequence does not require contiguous characters. Because only characters 'a' and 'b' exist, all 'a's form a palindrome, and all 'b's form a palindrome. The answer is therefore strictly bounded by 2: 1 if the entire input is already palindromic, and 2 otherwise.

## Questions that lead there

1. What is the fundamental difference between a substring and a subsequence?
2. If you extract all 'a's from any string, is that resulting subsequence a palindrome?
3. What is the maximum number of operations that could ever be needed for any binary string?

## Traps

- **Counting distinct characters.** Assuming mixed characters always require 2 operations misses full palindromes and fails `palindrome-mixed-even`.
- **Assuming partial symmetry suffices.** Checking only if the ends match without verifying the middle fails `non-palindrome-ends-match`.
- **Handling single characters.** Forgetting that length 1 strings are trivially palindromes fails `single-a`.

## Prerequisites

- Two-pointer palindrome validation.
- Definitions of subsequence versus substring.
