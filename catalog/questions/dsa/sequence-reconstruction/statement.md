You are given `nums`, an ordering of the integers `1` to `n`, and `sequences`, a list of integer lists.

Each list in `sequences` is a subsequence of `nums`: its values appear in `nums` in the same order, though not always next to each other. A list may be empty.

Call a sequence a supersequence when every list in `sequences` is a subsequence of it. Look at the shortest supersequences.

Return `true` if `nums` is the only shortest supersequence. Otherwise return `false`. That happens in two ways:

- Some value of `nums` is in no list. Then the values that are in some list, in the order of `nums`, form a shorter supersequence. In particular, when every list is empty or there are no lists, the empty sequence is the shortest one.
- Another order of all `n` values also keeps every list as a subsequence.

## Constraints

- `1 <= n <= 10^4`, and `nums.length == n`
- `nums` holds each integer from `1` to `n` exactly once
- `0 <= sequences.length <= 10^4`
- `0 <= sequences[i].length <= n`
- The total length of all the lists is at most `10^5`
- `1 <= sequences[i][j] <= n`, and the values inside one list are distinct
- Every list in `sequences` is a subsequence of `nums`
