## Pattern

Greedy selection combined with prefix sums and binary search.

## Key insight

A subsequence does not require elements to be adjacent or taken in original order. Because every element is positive, maximizing the count under a sum threshold means choosing the smallest available numbers first. Sorting and precomputing prefix sums turns each query into a binary search.

## Questions that lead there

1. If you can choose any elements, which ones use up the least sum per element?
2. Does the order of elements in the original array restrict which elements can form a subsequence?
3. Once the numbers are sorted, how can you represent the minimum sum needed to pick `k` elements?
4. How does the monotonicity of sorted prefix sums help evaluate multiple queries quickly?

## Traps

- **Requiring contiguous elements or given order.** Believing elements must be chosen in order without sorting fails `subsequence-order-trap`.
- **Using strict inequality.** Stopping when the sum equals the query target instead of allowing equality fails `strict-less-trap`.
- **Query smaller than every element.** When the smallest number exceeds the target, the answer must be 0; check `no-answer`.
- **Lower bound versus upper bound.** When the limit equals an exact prefix sum of the sorted array, a lower bound search excludes the match; this fails `strict-less-trap` too.

## Prerequisites

- Greedy choice and sorting.
- Prefix sums.
- Binary search (`upper_bound` / `bisect_right`).
