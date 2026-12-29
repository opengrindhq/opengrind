You get a list `nums` of positive integers and an integer `k`.

Take two values `a` and `b` from `nums`. Count the 1 bits in `a | b` (bitwise OR) and the 1 bits in `a & b` (bitwise AND), and add the two counts. The pair `(a, b)` is excellent when that sum is at least `k`.

<figure data-figure="question"></figure>

- A value that appears more than once in `nums` counts as one value.
- Pairs are ordered: `(a, b)` and `(b, a)` are two pairs when `a` and `b` differ.
- A value may be paired with itself, even if it appears only once. That is one pair.

Return the number of excellent pairs, or 0 if there are none.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 60`
