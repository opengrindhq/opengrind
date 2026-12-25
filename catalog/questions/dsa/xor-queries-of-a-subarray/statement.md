You are given a list of positive integers `arr` and a list `queries`. Each query is a pair `[left, right]` of positions in `arr`, counted from 0.

For each query, find the XOR of all the values from position `left` to position `right`, both ends included. XOR is the bitwise exclusive or, written `^` in most languages. If the range holds one value, the answer is that value.

Return a list of the answers, in the same order as `queries`. Values and queries can repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 3 * 10^4`
- `1 <= arr[i] <= 10^9`
- `1 <= queries.length <= 3 * 10^4`
- `queries[i].length == 2`
- `0 <= left <= right < arr.length`
