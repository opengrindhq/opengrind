You get an array `arr` of integers and a list of queries. Query number `i` names a part of the array by two positions, `starts[i]` and `ends[i]`. Positions count from 1, and both ends belong to the part. Values may repeat.

The median of a part is its middle value once the part is sorted from smallest to largest. For a part of length `len`, take the value at place `(len + 1) // 2` of the sorted part, counting from 1 and rounding the division down. So a part of length 3 uses place 2, and a part of length 4 also uses place 2.

Return one median for each query, in the same order as the queries.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 100000`
- `-1000000000 <= arr[i] <= 1000000000`
- `1 <= starts.length <= 100000`
- `starts.length == ends.length`
- `1 <= starts[i] <= ends[i] <= arr.length`
