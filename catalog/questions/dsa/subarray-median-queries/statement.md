You get an array `arr` of integers and a list of queries. Query number `i` names a part of the array by two positions, `starts[i]` and `ends[i]`. Both positions count from 1, and both are included in the part.

The median of a part is the value in the middle of the part once it is sorted from smallest to largest. For a part of length `len`, the median is the value at position `(len + 1) // 2` of the sorted part, counting from 1. So a part of length 3 uses position 2, and a part of length 4 also uses position 2.

Return one median for each query, in the same order as the queries.

## Constraints

- `1 <= arr.length <= 100000`
- `-1000000000 <= arr[i] <= 1000000000`
- `1 <= starts.length <= 100000`
- `starts.length == ends.length`
- `1 <= starts[i] <= ends[i] <= arr.length`
