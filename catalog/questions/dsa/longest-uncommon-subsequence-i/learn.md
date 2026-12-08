## Pattern

Mathematical reasoning and edge-case elimination.

## Key insight

A string is always a subsequence of itself. If string a differs from string b, the longer string can never appear as a subsequence inside the other string, making the longer string itself the longest possible uncommon subsequence. If the two strings are identical, every subsequence is common to both.

## Questions that lead there

1. What is the longest subsequence of any string?
2. If string a is longer than string b, can string a ever be a subsequence of string b?
3. If string a and string b have the same length but are distinct, can string a be a subsequence of string b?
4. What is the only case where no uncommon subsequence can be found?

## Traps

- **Assuming equal lengths mean equal strings.** Two distinct strings of the same length are not subsequences of each other, as tested in `same-length-distinct`.
- **Returning -1 when one string is a subsequence of the other.** If string a is a subsequence of b but b is longer, b cannot be a subsequence of a, so b is an uncommon subsequence. Fails `one-subsequence-of-other`.
- **Overcomplicating identical strings.** When two strings are completely equal, all subsequences match, which requires returning -1. Tested by `same-length-equal`.

## Prerequisites

- Subsequence definition.
- String equality and length operations.
