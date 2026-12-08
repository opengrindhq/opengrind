You have a list of whole numbers, `arr`, and three limits: `a`, `b` and `c`. Count the good triples.

A triple is three positions `i`, `j` and `k` in the list. It is good when all of these hold:

- `i < j < k`
- the gap between `arr[i]` and `arr[j]` is at most `a`
- the gap between `arr[j]` and `arr[k]` is at most `b`
- the gap between `arr[i]` and `arr[k]` is at most `c`

The gap between two values is the absolute difference between them. A gap equal to its limit is allowed.

Return how many good triples there are.

## Constraints

- `3 <= arr.length <= 100`
- `0 <= arr[i] <= 1000`
- `0 <= a, b, c <= 1000`
