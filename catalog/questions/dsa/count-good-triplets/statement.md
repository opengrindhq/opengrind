You have a list of whole numbers, `arr`, and three limits: `a`, `b` and `c`. Count the good triples.

A triple is three positions `i < j < k` in the list. It is good when all of these hold:

- the gap between `arr[i]` and `arr[j]` is at most `a`
- the gap between `arr[j]` and `arr[k]` is at most `b`
- the gap between `arr[i]` and `arr[k]` is at most `c`

The gap between two values is their absolute difference, so it is never negative.

<figure data-figure="question"></figure>

Values can repeat. Triples at different positions count separately, even when their values are the same.

Return how many good triples there are.

## Constraints

- `3 <= arr.length <= 100`
- `0 <= arr[i] <= 1000`
- `0 <= a, b, c <= 1000`
