## Pattern

Binary search on the answer with mathematical sum evaluation.

## Key insight

The minimum sum needed for an array with a peak value `v` at `index` is strictly monotonic with respect to `v`. Rather than simulating the array construction, evaluate the sum in constant time via arithmetic progression formulas for the left and right slopes, and binary search for the largest feasible peak.

## Questions that lead there

1. To maximize the value at `index` under a sum limit, what values should all other elements take?
2. How do elements change as you move left or right from `index`?
3. If elements decrease by 1 at each step, when do they stop decreasing?
4. If a peak of value `v` is feasible, can any peak smaller than `v` ever exceed the sum limit?
5. How does this monotonicity enable binary search?

## Traps

- **Ignoring the trailing 1s padding.** When a slope drops to 1 before reaching the array boundary, remaining cells must stay 1. Omitting these 1s underestimates the sum. Let them run `trap-flat-tail`.
- **Allowing values to drop to 0.** The problem specifies positive integers (nums[i] >= 1). Allowing values to drop to 0 causes off-by-one errors when n is close to max_sum. Let them run `trap-positive-integers`.

## Prerequisites

- Binary search on an integer domain.
- Arithmetic progression summation formulas.
- 64-bit integer overflow avoidance.
