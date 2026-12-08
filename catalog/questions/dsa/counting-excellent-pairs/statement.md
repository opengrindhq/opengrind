You get a list `nums` of positive whole numbers and a whole number `k`.

A pair `(a, b)` is excellent when both `a` and `b` appear in `nums`, and the number of 1 bits in `a | b` (bitwise OR) plus the number of 1 bits in `a & b` (bitwise AND) is at least `k`. Write each number in binary to count its 1 bits.

Each distinct value counts once, however many times it appears in `nums`. Pairs are ordered, so `(a, b)` and `(b, a)` are two different pairs when `a` and `b` differ. A pair where `a` and `b` are the same value still counts when that value is excellent with itself.

Return how many excellent pairs there are.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 60`
