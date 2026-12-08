You are given a text `text` of `n` uppercase letters.

A subsequence keeps the order of the letters it takes from `text`, and it may skip any of them. Find a string that can be read twice as a subsequence of `text`, in two separate copies. Each letter of the first copy comes from one index of `text`, and each letter of the second copy comes from another index. The two copies must not clash: for every position in the string, the index used by the first copy and the index used by the second copy must be different. An index may be used by both copies, as long as it never sits in the same position in both.

Return the length of the longest string that can be built twice this way. Return 0 if no letter can be used twice.

## Constraints

- `1 <= n <= 100`
- `text` contains only uppercase English letters.
