A binary array `nums` has length `n`. A split point, or split for short, is any index `i` from 0 to `n`, inclusive. The left part holds the elements at positions before `i`. The right part holds the element at position `i` and everything after it. When `i` is 0 the left part is empty, and when `i` is `n` the right part is empty.

The score of split `i` is the number of 0s in the left part plus the number of 1s in the right part.

<figure data-figure="question"></figure>

Return every split that has the highest score. You may return them in any order.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `nums`
- Each element of `nums` is `0` or `1`.
