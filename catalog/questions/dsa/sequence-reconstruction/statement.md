You are given `nums`, which holds each integer from `1` to `n` once, in some order. You are also given `sequences`, a list of integer lists.

Each list is a subsequence of `nums`: its values appear in `nums` in the same order, but not always next to each other. A list may be empty, and there may be no lists at all.

A sequence is a supersequence when every list in `sequences` is a subsequence of it. Return `true` if `nums` is the only shortest supersequence, and `false` otherwise.

<figure data-figure="question"></figure>

The answer is `false` in two cases:

- Some value of `nums` is in no list. Leaving it out gives a shorter supersequence.
- Another order of the same `n` values is a supersequence too.

If the lists hold no values, the empty sequence is the shortest supersequence, so the answer is `false`.

## Constraints

- `1 <= n <= 10^4`, and `nums.length == n`
- `nums` holds each integer from `1` to `n` exactly once
- `0 <= sequences.length <= 10^4`
- `0 <= sequences[i].length <= n`
- The total length of all the lists is at most `10^5`
- `1 <= sequences[i][j] <= n`, and the values inside one list are distinct
- Every list in `sequences` is a subsequence of `nums`
