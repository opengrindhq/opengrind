You are given an array `arr` of positive whole numbers, and a list `queries`. Each query is a pair `[left, right]` of positions in `arr`, with `left <= right`.

For each query, compute the XOR of every value from position `left` to position `right`, inclusive. XOR is the bitwise exclusive-or operation, the same one written `^` in most programming languages.

Return a list with one answer per query, in the same order as `queries`.

## Constraints

- `1 <= arr.length <= 3 * 10^4`
- `1 <= arr[i] <= 10^9`
- `1 <= queries.length <= 3 * 10^4`
- `queries[i].length == 2`
- `0 <= left <= right < arr.length`
